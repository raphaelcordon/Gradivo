using Gradivo.Application.Assessments;
using Gradivo.Application.Identity;
using Gradivo.Application.Questions;
using Gradivo.Data;
using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

[Collection(PostgreSqlCollection.Name)]
public sealed class PersistentAssessmentPostgreSqlIntegrationTests(PostgreSqlFixture databaseFixture)
{
    [Fact]
    public async Task StartOrGetActiveAsync_returns_one_persisted_session_with_balanced_topic_coverage()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<IPersistentAssessmentService>();
        var languageLevelId = await GetPublishedLanguageLevelIdAsync(provider, TestContext.Current.CancellationToken);

        var first = await service.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken);
        var second = await service.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken);

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(AssessmentQuestionSelection.QuestionsPerAssessment, first.Questions.Count);
        Assert.Equal(first.Questions.Count, second.Questions.Count);

        var questionCountByTopic = first.Questions
            .SelectMany(question => question.GrammarTopics)
            .GroupBy(topic => topic, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);

        Assert.Equal(9, questionCountByTopic.Count);
        Assert.All(
            questionCountByTopic.Values,
            questionCount => Assert.Equal(AssessmentQuestionSelection.QuestionsPerGrammarTopic, questionCount));

        await using var scope = provider.CreateAsyncScope();
        var storedCount = await scope.ServiceProvider.GetRequiredService<GradivoDbContext>()
            .AssessmentSessionQuestions
            .CountAsync(
                question => question.AssessmentSessionId == first.Id,
                TestContext.Current.CancellationToken);

        Assert.Equal(first.Questions.Count, storedCount);
    }

    [Fact]
    public async Task SubmitAnswerAsync_preserves_the_first_attempt_across_retries_and_completes_the_session()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<IPersistentAssessmentService>();
        var session = await service.StartOrGetActiveAsync(
            await GetPublishedLanguageLevelIdAsync(provider, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);
        var firstQuestion = session.Questions[0];

        var accepted = await service.SubmitAnswerAsync(
            session.Id,
            firstQuestion.Id,
            new FillBlankResponse("first answer"),
            TestContext.Current.CancellationToken);
        var retried = await service.SubmitAnswerAsync(
            session.Id,
            firstQuestion.Id,
            new FillBlankResponse("different answer"),
            TestContext.Current.CancellationToken);

        Assert.True(accepted.AcceptedNow);
        Assert.False(retried.AcceptedNow);
        Assert.Equal(accepted.IsCorrect, retried.IsCorrect);
        Assert.Equal(accepted.Score, retried.Score);

        foreach (var question in session.Questions.Skip(1))
        {
            await service.SubmitAnswerAsync(session.Id, question.Id, new FillBlankResponse("answer"), TestContext.Current.CancellationToken);
        }

        var completed = await service.GetSessionAsync(session.Id, TestContext.Current.CancellationToken);

        Assert.NotNull(completed);
        Assert.Equal(AssessmentSessionStatus.Completed, completed.Status);
        Assert.Equal(completed.Questions.Count, completed.AnsweredQuestionCount);

        await using var scope = provider.CreateAsyncScope();
        var storedAttempt = await scope.ServiceProvider.GetRequiredService<GradivoDbContext>()
            .QuestionAttempts
            .SingleAsync(attempt => attempt.AssessmentSessionQuestionId == firstQuestion.Id, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains("first answer", storedAttempt.Response, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Terminal_session_rejects_a_new_answer_but_returns_an_existing_attempt()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<IPersistentAssessmentService>();
        var session = await service.StartOrGetActiveAsync(
            await GetPublishedLanguageLevelIdAsync(provider, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);
        var answeredQuestion = session.Questions[0];
        var unansweredQuestion = session.Questions[1];

        await service.SubmitAnswerAsync(
            session.Id,
            answeredQuestion.Id,
            new FillBlankResponse("answer"),
            TestContext.Current.CancellationToken);
        await service.AbandonAsync(session.Id, TestContext.Current.CancellationToken);

        await using var terminalProvider = CreateServiceProvider(connectionString, learnerId);
        var terminalService = terminalProvider.GetRequiredService<IPersistentAssessmentService>();
        var existing = await terminalService.SubmitAnswerAsync(
            session.Id,
            answeredQuestion.Id,
            new FillBlankResponse("retry"),
            TestContext.Current.CancellationToken);

        Assert.False(existing.AcceptedNow);
        Assert.Equal(AssessmentSessionStatus.Abandoned, existing.SessionStatus);
        await Assert.ThrowsAsync<PersistentAssessmentTerminalException>(() =>
            terminalService.SubmitAnswerAsync(
                session.Id,
                unansweredQuestion.Id,
                new FillBlankResponse("new"),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AbandonAsync_ends_the_active_session_and_allows_a_new_start()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<IPersistentAssessmentService>();
        var languageLevelId = await GetPublishedLanguageLevelIdAsync(provider, TestContext.Current.CancellationToken);
        var active = await service.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken);

        var abandoned = await service.AbandonAsync(active.Id, TestContext.Current.CancellationToken);
        var replacement = await service.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken);

        Assert.Equal(AssessmentSessionStatus.Abandoned, abandoned.Status);
        Assert.NotEqual(active.Id, replacement.Id);
        Assert.Equal(AssessmentSessionStatus.InProgress, replacement.Status);
    }

    [Fact]
    public async Task Sessions_and_submissions_are_scoped_to_the_authenticated_learner()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var ownerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var otherLearnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var ownerProvider = CreateServiceProvider(connectionString, ownerId);
        await using var otherProvider = CreateServiceProvider(connectionString, otherLearnerId);
        var ownerService = ownerProvider.GetRequiredService<IPersistentAssessmentService>();
        var otherService = otherProvider.GetRequiredService<IPersistentAssessmentService>();
        var session = await ownerService.StartOrGetActiveAsync(
            await GetPublishedLanguageLevelIdAsync(ownerProvider, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);

        Assert.Null(await otherService.GetSessionAsync(session.Id, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<PersistentAssessmentNotFoundException>(() =>
            otherService.SubmitAnswerAsync(
                session.Id,
                session.Questions[0].Id,
                new FillBlankResponse("answer"),
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Concurrent_starts_return_the_same_single_active_session()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var firstProvider = CreateServiceProvider(connectionString, learnerId);
        await using var secondProvider = CreateServiceProvider(connectionString, learnerId);
        var languageLevelId = await GetPublishedLanguageLevelIdAsync(firstProvider, TestContext.Current.CancellationToken);
        var firstService = firstProvider.GetRequiredService<IPersistentAssessmentService>();
        var secondService = secondProvider.GetRequiredService<IPersistentAssessmentService>();

        var sessions = await Task.WhenAll(
            firstService.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken),
            secondService.StartOrGetActiveAsync(languageLevelId, TestContext.Current.CancellationToken));

        Assert.Equal(sessions[0].Id, sessions[1].Id);

        await using var scope = firstProvider.CreateAsyncScope();
        var activeSessionCount = await scope.ServiceProvider.GetRequiredService<GradivoDbContext>()
            .AssessmentSessions
            .CountAsync(
                item => item.LearnerId == learnerId
                    && item.LanguageLevelId == languageLevelId
                    && item.Status == AssessmentSessionStatus.InProgress,
                TestContext.Current.CancellationToken);

        Assert.Equal(1, activeSessionCount);
    }

    [Fact]
    public async Task Concurrent_submissions_for_the_same_question_persist_one_immutable_attempt()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var setupProvider = CreateServiceProvider(connectionString, learnerId);
        var setupService = setupProvider.GetRequiredService<IPersistentAssessmentService>();
        var session = await setupService.StartOrGetActiveAsync(
            await GetPublishedLanguageLevelIdAsync(setupProvider, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);
        var question = session.Questions[0];
        await using var firstProvider = CreateServiceProvider(connectionString, learnerId);
        await using var secondProvider = CreateServiceProvider(connectionString, learnerId);
        var firstService = firstProvider.GetRequiredService<IPersistentAssessmentService>();
        var secondService = secondProvider.GetRequiredService<IPersistentAssessmentService>();

        var submissions = await Task.WhenAll(
            firstService.SubmitAnswerAsync(
                session.Id,
                question.Id,
                new FillBlankResponse("first concurrent answer"),
                TestContext.Current.CancellationToken),
            secondService.SubmitAnswerAsync(
                session.Id,
                question.Id,
                new FillBlankResponse("second concurrent answer"),
                TestContext.Current.CancellationToken));

        Assert.Equal(1, submissions.Count(submission => submission.AcceptedNow));

        await using var scope = setupProvider.CreateAsyncScope();
        var attempts = await scope.ServiceProvider.GetRequiredService<GradivoDbContext>()
            .QuestionAttempts
            .Where(item => item.AssessmentSessionQuestionId == question.Id)
            .ToListAsync(TestContext.Current.CancellationToken);

        Assert.Single(attempts);
        Assert.True(
            attempts[0].Response.Contains("first concurrent answer", StringComparison.Ordinal)
            || attempts[0].Response.Contains("second concurrent answer", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Concurrent_submissions_for_the_final_questions_complete_the_session()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var setupProvider = CreateServiceProvider(connectionString, learnerId);
        var setupService = setupProvider.GetRequiredService<IPersistentAssessmentService>();
        var session = await setupService.StartOrGetActiveAsync(
            await GetPublishedLanguageLevelIdAsync(setupProvider, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);
        var finalQuestions = session.Questions.Take(2).ToList();

        foreach (var question in session.Questions.Skip(2))
        {
            await setupService.SubmitAnswerAsync(
                session.Id,
                question.Id,
                new FillBlankResponse("prepared answer"),
                TestContext.Current.CancellationToken);
        }

        await using var firstProvider = CreateServiceProvider(connectionString, learnerId);
        await using var secondProvider = CreateServiceProvider(connectionString, learnerId);
        var firstService = firstProvider.GetRequiredService<IPersistentAssessmentService>();
        var secondService = secondProvider.GetRequiredService<IPersistentAssessmentService>();

        var submissions = await Task.WhenAll(
            firstService.SubmitAnswerAsync(
                session.Id,
                finalQuestions[0].Id,
                new FillBlankResponse("first final answer"),
                TestContext.Current.CancellationToken),
            secondService.SubmitAnswerAsync(
                session.Id,
                finalQuestions[1].Id,
                new FillBlankResponse("second final answer"),
                TestContext.Current.CancellationToken));

        Assert.All(submissions, submission => Assert.True(submission.AcceptedNow));

        await using var verificationProvider = CreateServiceProvider(connectionString, learnerId);
        var completed = await verificationProvider.GetRequiredService<IPersistentAssessmentService>()
            .GetSessionAsync(session.Id, TestContext.Current.CancellationToken);

        Assert.NotNull(completed);
        Assert.Equal(AssessmentSessionStatus.Completed, completed.Status);
        Assert.Equal(completed.Questions.Count, completed.AnsweredQuestionCount);
    }

    private static ServiceProvider CreateServiceProvider(string connectionString, Guid learnerId)
    {
        var configuration = new ConfigurationManager
        {
            ["ConnectionStrings:GradivoDatabase"] = connectionString
        };
        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);
        services.AddScoped<IAuthenticatedLearnerService>(_ => new TestAuthenticatedLearnerService(learnerId));
        services.AddScoped<IQuestionEvaluator, AlwaysCorrectQuestionEvaluator>();

        return services.BuildServiceProvider();
    }

    private static async Task<Guid> CreateLearnerAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        var options = new DbContextOptionsBuilder<GradivoDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        await using var context = new GradivoDbContext(options);
        var learner = new Learner
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "Assessment integration learner",
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        context.Learners.Add(learner);
        await context.SaveChangesAsync(cancellationToken);

        return learner.Id;
    }

    private static async Task<Guid> GetPublishedLanguageLevelIdAsync(
        ServiceProvider provider,
        CancellationToken cancellationToken)
    {
        await using var scope = provider.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<GradivoDbContext>()
            .LanguageLevels
            .Where(level => level.IsPublished && level.ArchivedAtUtc == null)
            .OrderBy(level => level.Id)
            .Select(level => level.Id)
            .FirstAsync(cancellationToken);
    }

    private sealed class TestAuthenticatedLearnerService(Guid learnerId) : IAuthenticatedLearnerService
    {
        private readonly AuthenticatedLearnerDto _learner =
            new(learnerId, "Assessment integration learner");

        public Task<AuthenticatedLearnerDto?> GetExistingLearnerAsync(
            CancellationToken cancellationToken = default) => Task.FromResult<AuthenticatedLearnerDto?>(_learner);

        public Task<AuthenticatedLearnerDto> EnsureLearnerAsync(
            CancellationToken cancellationToken = default) => Task.FromResult(_learner);
    }

    private sealed class AlwaysCorrectQuestionEvaluator : IQuestionEvaluator
    {
        public QuestionEvaluationResult Evaluate(
            QuestionType questionType,
            QuestionConfiguration configuration,
            QuestionResponse response) => new(questionType, true, 1m);
    }
}
