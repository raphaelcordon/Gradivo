using Gradivo.Application.Assessments;
using Gradivo.Application.LearningPath;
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
public sealed class LearningPathQueryServicePostgreSqlIntegrationTests(PostgreSqlFixture databaseFixture)
{
    [Fact]
    public async Task GetAsync_for_guest_omits_learner_evidence_and_exposes_product_availability()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        await using var provider = CreateServiceProvider(connectionString);
        var service = provider.GetRequiredService<ILearningPathQueryService>();

        var path = await service.GetAsync("de", null, TestContext.Current.CancellationToken);

        Assert.NotNull(path);
        Assert.Null(path.CurrentStageId);
        Assert.Contains(path.Levels, level => level.Level == CefrLevel.A1 && level.Availability == LearningPathAvailability.Available);
        Assert.Contains(path.Levels, level => level.Level == CefrLevel.A2 && level.Availability == LearningPathAvailability.ComingLater);
        var a1 = Assert.Single(path.Levels, level => level.Level == CefrLevel.A1);
        Assert.Contains(a1.Stages, stage => stage.Code == "A1.1" && stage.Availability == LearningPathAvailability.Available);
        Assert.Contains(a1.Stages, stage => stage.Code == "A1.2" && stage.Availability == LearningPathAvailability.Planned);
        var a11 = Assert.Single(a1.Stages, stage => stage.Code == "A1.1");
        Assert.Equal(90, a11.VocabularyTopics.Sum(topic => topic.ItemCount));
        Assert.Equal(
            [
                "Personal information",
                "Family and people",
                "Daily life and places",
                "Learning and classroom",
                "Basic communication"
            ],
            a11.VocabularyTopics.Select(topic => topic.Name).ToList());
        Assert.All(a11.VocabularyTopics, topic => Assert.Null(topic.FamiliarityState));
        Assert.All(
            a1.Stages.SelectMany(stage => stage.Competencies),
            competency => Assert.Null(competency.EvidenceState));
    }

    [Theory]
    [InlineData(0, 0, LearningPathEvidenceState.NotAssessed)]
    [InlineData(3, 3, LearningPathEvidenceState.Developing)]
    [InlineData(4, 2, LearningPathEvidenceState.Developing)]
    [InlineData(4, 3, LearningPathEvidenceState.Demonstrated)]
    public async Task GetAsync_derives_evidence_state_from_snapshot_attempts(
        int answerCount,
        int correctCount,
        LearningPathEvidenceState expectedState)
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var topic = await GetTopicAsync(connectionString, TestContext.Current.CancellationToken);

        if (answerCount > 0)
        {
            await AddSnapshotAttemptsAsync(
                connectionString,
                learnerId,
                topic.Id,
                answerCount,
                correctCount,
                TestContext.Current.CancellationToken);
        }

        await using var provider = CreateServiceProvider(connectionString);
        var path = await provider.GetRequiredService<ILearningPathQueryService>()
            .GetAsync("de", learnerId, TestContext.Current.CancellationToken);

        var competency = Assert.Single(
            path!.Levels.SelectMany(level => level.Stages).SelectMany(stage => stage.Competencies),
            item => item.Id == topic.Id);

        Assert.Equal(expectedState, competency.EvidenceState);
    }

    [Fact]
    public async Task GetAsync_uses_snapshot_topic_attribution_instead_of_mutable_source_mapping()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var topics = await GetTopicsAsync(connectionString, TestContext.Current.CancellationToken);
        var snapshotTopic = topics[0];
        var sourceTopic = topics[1];

        await AddSnapshotAttemptsAsync(
            connectionString,
            learnerId,
            snapshotTopic.Id,
            1,
            1,
            TestContext.Current.CancellationToken,
            sourceTopic.Id);

        await using var provider = CreateServiceProvider(connectionString);
        var path = await provider.GetRequiredService<ILearningPathQueryService>()
            .GetAsync("de", learnerId, TestContext.Current.CancellationToken);
        var competencies = path!.Levels.SelectMany(level => level.Stages).SelectMany(stage => stage.Competencies).ToList();

        Assert.Equal(
            LearningPathEvidenceState.Developing,
            Assert.Single(competencies, item => item.Id == snapshotTopic.Id).EvidenceState);
        Assert.Equal(
            LearningPathEvidenceState.NotAssessed,
            Assert.Single(competencies, item => item.Id == sourceTopic.Id).EvidenceState);
    }

    [Fact]
    public async Task GetAsync_prefers_active_assessment_stage_over_completed_and_target_stages()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var context = CreateDbContext(connectionString);
        var language = await context.Languages.SingleAsync(item => item.Code == "de", TestContext.Current.CancellationToken);
        var a11 = await context.LanguageLevels.SingleAsync(item => item.Code == "A1.1", TestContext.Current.CancellationToken);
        var target = new LanguageLevel
        {
            Id = Guid.CreateVersion7(),
            LanguageId = language.Id,
            Code = "A1.target",
            DisplayName = "Target stage",
            CefrLevel = CefrLevel.A1,
            Sequence = 20,
            IsPublished = true,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        context.LanguageLevels.Add(target);
        context.LearnerLanguages.Add(new LearnerLanguage
        {
            Id = Guid.CreateVersion7(),
            LearnerId = learnerId,
            LanguageId = language.Id,
            TargetLevelId = target.Id,
            IsPrimary = true,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        context.AssessmentSessions.Add(new AssessmentSession
        {
            Id = Guid.CreateVersion7(),
            LearnerId = learnerId,
            LanguageLevelId = a11.Id,
            Status = AssessmentSessionStatus.Completed,
            StartedAtUtc = DateTimeOffset.UtcNow.AddDays(-2),
            CompletedAtUtc = DateTimeOffset.UtcNow.AddDays(-1),
            CreatedAtUtc = DateTimeOffset.UtcNow.AddDays(-2)
        });
        context.AssessmentSessions.Add(new AssessmentSession
        {
            Id = Guid.CreateVersion7(),
            LearnerId = learnerId,
            LanguageLevelId = a11.Id,
            Status = AssessmentSessionStatus.InProgress,
            StartedAtUtc = DateTimeOffset.UtcNow,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        await using var provider = CreateServiceProvider(connectionString);
        var path = await provider.GetRequiredService<ILearningPathQueryService>()
            .GetAsync("de", learnerId, TestContext.Current.CancellationToken);

        Assert.Equal(a11.Id, path!.CurrentStageId);
    }

    [Fact]
    public async Task GetAsync_rolls_up_self_assessed_vocabulary_by_topic_without_using_competency_evidence_states()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await SetVocabularyStatesAsync(connectionString, learnerId, TestContext.Current.CancellationToken);

        await using var provider = CreateServiceProvider(connectionString);
        var path = await provider.GetRequiredService<ILearningPathQueryService>()
            .GetAsync("de", learnerId, TestContext.Current.CancellationToken);
        var vocabularyTopics = path!.Levels
            .SelectMany(level => level.Stages)
            .Single(stage => stage.Code == "A1.1")
            .VocabularyTopics;

        var personalInformation = Assert.Single(vocabularyTopics, topic => topic.Code == "personal-information");
        var familyAndPeople = Assert.Single(vocabularyTopics, topic => topic.Code == "family-and-people");

        Assert.Equal(3, personalInformation.ConfidentCount);
        Assert.Equal(LearningPathVocabularyFamiliarityState.Learning, personalInformation.FamiliarityState);
        Assert.True(familyAndPeople.ConfidentCount * 4 >= familyAndPeople.ItemCount * 3);
        Assert.Equal(LearningPathVocabularyFamiliarityState.Confident, familyAndPeople.FamiliarityState);
    }

    private static ServiceProvider CreateServiceProvider(string connectionString)
    {
        var configuration = new ConfigurationManager { ["ConnectionStrings:GradivoDatabase"] = connectionString };
        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }

    private static async Task<Guid> CreateLearnerAsync(string connectionString, CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);
        var learner = new Learner { Id = Guid.CreateVersion7(), DisplayName = "Learning path learner", CreatedAtUtc = DateTimeOffset.UtcNow };
        context.Learners.Add(learner);
        await context.SaveChangesAsync(cancellationToken);
        return learner.Id;
    }

    private static async Task<(Guid Id, string Code)> GetTopicAsync(string connectionString, CancellationToken cancellationToken) =>
        (await GetTopicsAsync(connectionString, cancellationToken))[0];

    private static async Task<List<(Guid Id, string Code)>> GetTopicsAsync(string connectionString, CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);
        return await context.GrammarTopicLevels
            .Where(item => item.LanguageLevel.Code == "A1.1")
            .OrderBy(item => item.GrammarTopic.SortOrder)
            .Select(item => new ValueTuple<Guid, string>(item.GrammarTopicId, item.GrammarTopic.Code))
            .ToListAsync(cancellationToken);
    }

    private static async Task AddSnapshotAttemptsAsync(
        string connectionString,
        Guid learnerId,
        Guid snapshotTopicId,
        int answerCount,
        int correctCount,
        CancellationToken cancellationToken,
        Guid? sourceTopicId = null)
    {
        await using var context = CreateDbContext(connectionString);
        var level = await context.LanguageLevels.SingleAsync(item => item.Code == "A1.1", cancellationToken);
        var session = new AssessmentSession
        {
            Id = Guid.CreateVersion7(), LearnerId = learnerId, LanguageLevelId = level.Id,
            Status = AssessmentSessionStatus.Completed, StartedAtUtc = DateTimeOffset.UtcNow,
            CompletedAtUtc = DateTimeOffset.UtcNow, CreatedAtUtc = DateTimeOffset.UtcNow
        };
        context.AssessmentSessions.Add(session);

        for (var index = 0; index < answerCount; index++)
        {
            var sourceQuestion = await CreateSourceQuestionAsync(context, level.Id, sourceTopicId ?? snapshotTopicId, cancellationToken);
            var snapshot = new AssessmentQuestionSnapshot(
                AssessmentQuestionSnapshotSerializer.CurrentSchemaVersion,
                QuestionType.FillBlank,
                "Snapshot question",
                new QuestionConfiguration { AcceptedAnswers = ["answer"] },
                null,
                sourceQuestion.Id,
                [new AssessmentSnapshotGrammarTopic(snapshotTopicId, "snapshot", "Snapshot topic", 1m)]);
            var sessionQuestion = new AssessmentSessionQuestion
            {
                Id = Guid.CreateVersion7(), AssessmentSessionId = session.Id, SourceQuestionId = sourceQuestion.Id,
                Sequence = index + 1, Snapshot = AssessmentQuestionSnapshotSerializer.Serialize(snapshot), CreatedAtUtc = DateTimeOffset.UtcNow
            };
            context.AssessmentSessionQuestions.Add(sessionQuestion);
            context.QuestionAttempts.Add(new QuestionAttempt
            {
                Id = Guid.CreateVersion7(), AssessmentSessionQuestionId = sessionQuestion.Id, Response = "{}",
                IsCorrect = index < correctCount, Score = index < correctCount ? 1m : 0m,
                AnsweredAtUtc = DateTimeOffset.UtcNow, CreatedAtUtc = DateTimeOffset.UtcNow
            });
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SetVocabularyStatesAsync(
        string connectionString,
        Guid learnerId,
        CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);
        var topicItems = await context.VocabularyItemTopics
            .Where(link => link.VocabularyItem.VocabularyItemLevels.Any(level => level.LanguageLevel.Code == "A1.1"))
            .Select(link => new { link.VocabularyTopic.Code, link.VocabularyItemId })
            .ToListAsync(cancellationToken);
        var personalInformationItemIds = topicItems
            .Where(item => item.Code == "personal-information")
            .Select(item => item.VocabularyItemId)
            .Distinct()
            .Take(3)
            .ToList();
        var familyAndPeopleItemIds = topicItems
            .Where(item => item.Code == "family-and-people")
            .Select(item => item.VocabularyItemId)
            .Distinct()
            .ToList();

        var confidentItemIds = personalInformationItemIds
            .Concat(familyAndPeopleItemIds)
            .Distinct()
            .ToList();
        context.LearnerVocabularyItems.AddRange(confidentItemIds.Select(itemId => new LearnerVocabularyItem
        {
            Id = Guid.CreateVersion7(),
            LearnerId = learnerId,
            VocabularyItemId = itemId,
            SelfAssessmentStatus = LearnerVocabularyStatus.Confident,
            SelfAssessedAtUtc = DateTimeOffset.UtcNow,
            CreatedAtUtc = DateTimeOffset.UtcNow
        }));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task<Question> CreateSourceQuestionAsync(GradivoDbContext context, Guid levelId, Guid topicId, CancellationToken cancellationToken)
    {
        var languageId = await context.LanguageLevels.Where(item => item.Id == levelId).Select(item => item.LanguageId).SingleAsync(cancellationToken);
        var question = new Question
        {
            Id = Guid.CreateVersion7(), LanguageId = languageId, QuestionType = QuestionType.FillBlank,
            Prompt = "Source question", Configuration = "{\"Options\":null,\"CorrectOptionId\":null,\"AcceptedAnswers\":[\"answer\"],\"CaseSensitive\":false}",
            SortOrder = 9999, IsPublished = true, CreatedAtUtc = DateTimeOffset.UtcNow
        };
        context.Questions.Add(question);
        context.QuestionLevels.Add(new QuestionLevel { Id = Guid.CreateVersion7(), QuestionId = question.Id, LanguageLevelId = levelId, CreatedAtUtc = DateTimeOffset.UtcNow });
        context.QuestionGrammarTopics.Add(new QuestionGrammarTopic { Id = Guid.CreateVersion7(), QuestionId = question.Id, GrammarTopicId = topicId, Weight = 1m, CreatedAtUtc = DateTimeOffset.UtcNow });
        return question;
    }

    private static GradivoDbContext CreateDbContext(string connectionString) => new(new DbContextOptionsBuilder<GradivoDbContext>().UseNpgsql(connectionString).Options);
}
