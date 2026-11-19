using System.Text.Json;
using Gradivo.Application.Assessments;
using Gradivo.Application.Identity;
using Gradivo.Application.Questions;
using Gradivo.Data;
using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Gradivo.Infrastructure.Assessments;

internal sealed class PersistentAssessmentService(
    GradivoDbContext dbContext,
    IAuthenticatedLearnerService authenticatedLearnerService,
    IQuestionEvaluator evaluator) : IPersistentAssessmentService
{
    public async Task<PersistentAssessmentSessionDto> StartOrGetActiveAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var active = await LoadSessionAsync(
            learner.LearnerId,
            languageLevelId,
            null,
            cancellationToken);

        if (active is not null)
        {
            return ToDto(active);
        }

        var levelExists = await dbContext.LanguageLevels.AnyAsync(
            level => level.Id == languageLevelId
                && level.IsPublished
                && level.ArchivedAtUtc == null
                && level.Language.IsPublished
                && level.Language.ArchivedAtUtc == null,
            cancellationToken);

        if (!levelExists)
        {
            throw new PersistentAssessmentNotFoundException();
        }

        var questions = await dbContext.Questions
            .Where(question =>
                question.IsPublished
                && question.ArchivedAtUtc == null
                && question.Language.IsPublished
                && question.Language.ArchivedAtUtc == null
                && (question.QuestionType == QuestionType.MultipleChoice
                    || question.QuestionType == QuestionType.FillBlank)
                && question.QuestionLevels.Any(link => link.LanguageLevelId == languageLevelId))
            .Include(question => question.QuestionGrammarTopics)
            .ThenInclude(link => link.GrammarTopic)
            .Include(question => question.QuestionVocabularyItems)
            .ThenInclude(link => link.VocabularyItem)
            .OrderBy(question => question.SortOrder)
            .ThenBy(question => question.Id)
            .ToListAsync(cancellationToken);

        if (questions.Count == 0)
        {
            throw new InvalidOperationException("No eligible questions are available for this language level.");
        }

        var questionCount = Math.Min(AssessmentQuestionSelection.QuestionsPerAssessment, questions.Count);
        var coverageQuestions = questions
            .SelectMany(question => question.QuestionGrammarTopics.Select(topic => new
            {
                TopicId = topic.GrammarTopicId,
                Question = question
            }))
            .GroupBy(item => item.TopicId)
            .SelectMany(group => group
                .OrderBy(_ => Random.Shared.Next())
                .Take(AssessmentQuestionSelection.QuestionsPerGrammarTopic)
                .Select(item => item.Question))
            .DistinctBy(question => question.Id)
            .OrderBy(_ => Random.Shared.Next())
            .Take(questionCount)
            .ToList();

        var selectedQuestions = coverageQuestions
            .Concat(questions
                .Except(coverageQuestions)
                .OrderBy(_ => Random.Shared.Next())
                .Take(questionCount - coverageQuestions.Count))
            .OrderBy(_ => Random.Shared.Next())
            .ToList();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var session = new AssessmentSession
        {
            Id = Guid.CreateVersion7(),
            LearnerId = learner.LearnerId,
            LanguageLevelId = languageLevelId,
            Status = AssessmentSessionStatus.InProgress,
            StartedAtUtc = DateTimeOffset.UtcNow,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        foreach (var questionWithIndex in selectedQuestions.Select((question, index) => new { question, index }))
        {
            var question = questionWithIndex.question;
            var topics = question.QuestionGrammarTopics
                .Select(topic => new AssessmentSnapshotGrammarTopic(
                    topic.GrammarTopicId,
                    topic.GrammarTopic.Code,
                    topic.GrammarTopic.Name,
                    topic.Weight))
                .ToList();

            var vocabularyItems = question.QuestionVocabularyItems
                .OrderByDescending(item => item.Weight)
                .ThenBy(item => item.VocabularyItem.Lemma)
                .Select(item => new AssessmentSnapshotVocabularyItem(
                    item.VocabularyItemId,
                    item.VocabularyItem.Lemma,
                    item.VocabularyItem.Translation,
                    item.Weight))
                .ToList();

            var snapshot = new AssessmentQuestionSnapshot(
                AssessmentQuestionSnapshotSerializer.CurrentSchemaVersion,
                question.QuestionType,
                question.Prompt,
                question.GetQuestionConfiguration(),
                question.Explanation,
                question.Id,
                topics,
                vocabularyItems);

            session.AssessmentSessionQuestions.Add(new AssessmentSessionQuestion
            {
                Id = Guid.CreateVersion7(),
                AssessmentSessionId = session.Id,
                SourceQuestionId = question.Id,
                Sequence = questionWithIndex.index + 1,
                Snapshot = AssessmentQuestionSnapshotSerializer.Serialize(snapshot),
                CreatedAtUtc = DateTimeOffset.UtcNow
            });
        }

        dbContext.AssessmentSessions.Add(session);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return ToDto(session);
        }
        catch (DbUpdateException exception) when (IsActiveSessionConflict(exception))
        {
            await transaction.RollbackAsync(cancellationToken);
            DetachPendingChanges();

            var winner = await LoadSessionAsync(
                learner.LearnerId,
                languageLevelId,
                null,
                cancellationToken);

            if (winner is null)
            {
                throw;
            }

            return ToDto(winner);
        }
    }

    public async Task<PersistentAssessmentSessionDto?> GetSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var session = await LoadSessionAsync(learner.LearnerId, null, sessionId, cancellationToken);

        return session is null ? null : ToDto(session);
    }

    public async Task<IReadOnlyList<PersistentAssessmentSessionDto>> GetSessionsAsync(
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);

        var sessions = await dbContext.AssessmentSessions
            .AsNoTracking()
            .Include(session => session.AssessmentSessionQuestions)
            .ThenInclude(question => question.QuestionAttempt)
            .Where(session => session.LearnerId == learner.LearnerId)
            .OrderByDescending(session => session.StartedAtUtc)
            .ToListAsync(cancellationToken);

        return sessions.Select(ToDto).ToList();
    }

    public async Task<PersistentAssessmentSessionDto> AbandonAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var lockAcquired = await LockOwnedSessionAsync(
            sessionId,
            learner.LearnerId,
            cancellationToken);

        if (!lockAcquired)
        {
            throw new PersistentAssessmentNotFoundException();
        }

        var session = await LoadSessionAsync(learner.LearnerId, null, sessionId, cancellationToken)
            ?? throw new PersistentAssessmentNotFoundException();

        if (session.Status == AssessmentSessionStatus.InProgress)
        {
            session.Status = AssessmentSessionStatus.Abandoned;
            session.AbandonedAtUtc = DateTimeOffset.UtcNow;
            session.UpdatedAtUtc = DateTimeOffset.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return ToDto(session);
    }

    public async Task<PersistentAssessmentSubmissionDto> SubmitAnswerAsync(
        Guid sessionId,
        Guid assignedQuestionId,
        QuestionResponse response,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var lockAcquired = await LockOwnedSessionAsync(
            sessionId,
            learner.LearnerId,
            cancellationToken);

        if (!lockAcquired)
        {
            throw new PersistentAssessmentNotFoundException();
        }

        var session = await LoadSessionAsync(learner.LearnerId, null, sessionId, cancellationToken)
            ?? throw new PersistentAssessmentNotFoundException();
        var assigned = session.AssessmentSessionQuestions.SingleOrDefault(question => question.Id == assignedQuestionId)
            ?? throw new PersistentAssessmentNotFoundException();

        if (assigned.QuestionAttempt is { } existing)
        {
            await transaction.CommitAsync(cancellationToken);

            return new PersistentAssessmentSubmissionDto(
                assigned.Id,
                false,
                existing.IsCorrect,
                existing.Score,
                AssessmentQuestionSnapshotSerializer.Deserialize(assigned.Snapshot).Explanation,
                session.Status,
                session.Status == AssessmentSessionStatus.Completed);
        }

        if (session.Status != AssessmentSessionStatus.InProgress)
        {
            throw new PersistentAssessmentTerminalException();
        }

        var snapshot = AssessmentQuestionSnapshotSerializer.Deserialize(assigned.Snapshot);
        var evaluation = evaluator.Evaluate(snapshot.QuestionType, snapshot.Configuration, response);
        var attempt = new QuestionAttempt
        {
            Id = Guid.CreateVersion7(),
            AssessmentSessionQuestionId = assigned.Id,
            Response = SerializeResponse(response),
            IsCorrect = evaluation.IsCorrect,
            Score = evaluation.Score,
            AnsweredAtUtc = DateTimeOffset.UtcNow,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        dbContext.QuestionAttempts.Add(attempt);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);

            var assignedQuestionCount = await dbContext.AssessmentSessionQuestions.CountAsync(
                question => question.AssessmentSessionId == session.Id,
                cancellationToken);
            var answeredQuestionCount = await dbContext.QuestionAttempts
                .Where(questionAttempt =>
                    questionAttempt.AssessmentSessionQuestion.AssessmentSessionId == session.Id)
                .CountAsync(cancellationToken);

            if (assignedQuestionCount > 0 && answeredQuestionCount == assignedQuestionCount)
            {
                session.Status = AssessmentSessionStatus.Completed;
                session.CompletedAtUtc = DateTimeOffset.UtcNow;
                session.UpdatedAtUtc = DateTimeOffset.UtcNow;

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            return new PersistentAssessmentSubmissionDto(
                assigned.Id,
                true,
                evaluation.IsCorrect,
                evaluation.Score,
                snapshot.Explanation,
                session.Status,
                session.Status == AssessmentSessionStatus.Completed);
        }
        catch (DbUpdateException exception) when (IsAttemptConflict(exception))
        {
            await transaction.RollbackAsync(cancellationToken);
            DetachPendingChanges();

            var persistedSession = await LoadSessionAsync(
                    learner.LearnerId,
                    null,
                    sessionId,
                    cancellationToken)
                ?? throw new PersistentAssessmentNotFoundException();
            var persistedQuestion = persistedSession.AssessmentSessionQuestions
                .SingleOrDefault(question => question.Id == assignedQuestionId)
                ?? throw new PersistentAssessmentNotFoundException();
            var persistedAttempt = persistedQuestion.QuestionAttempt;

            if (persistedAttempt is null)
            {
                throw;
            }

            var persistedSnapshot = AssessmentQuestionSnapshotSerializer.Deserialize(persistedQuestion.Snapshot);

            return new PersistentAssessmentSubmissionDto(
                persistedQuestion.Id,
                false,
                persistedAttempt.IsCorrect,
                persistedAttempt.Score,
                persistedSnapshot.Explanation,
                persistedSession.Status,
                persistedSession.Status == AssessmentSessionStatus.Completed);
        }
    }

    private Task<AssessmentSession?> LoadSessionAsync(
        Guid learnerId,
        Guid? languageLevelId,
        Guid? sessionId,
        CancellationToken cancellationToken)
    {
        return dbContext.AssessmentSessions
            .Include(session => session.AssessmentSessionQuestions)
            .ThenInclude(question => question.QuestionAttempt)
            .Where(session =>
                session.LearnerId == learnerId
                && (!languageLevelId.HasValue || session.LanguageLevelId == languageLevelId)
                && (!sessionId.HasValue || session.Id == sessionId)
                && (!languageLevelId.HasValue || session.Status == AssessmentSessionStatus.InProgress))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private void DetachPendingChanges() => dbContext.ChangeTracker.Clear();

    private async Task<bool> LockOwnedSessionAsync(
        Guid sessionId,
        Guid learnerId,
        CancellationToken cancellationToken)
    {
        var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
        var transaction = (NpgsqlTransaction)dbContext.Database.CurrentTransaction!
            .GetDbTransaction();

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT id
            FROM assessment_session
            WHERE id = @sessionId
              AND learner_id = @learnerId
            FOR UPDATE;
            """;
        command.Parameters.Add(new NpgsqlParameter<Guid>("sessionId", sessionId));
        command.Parameters.Add(new NpgsqlParameter<Guid>("learnerId", learnerId));

        var lockedSessionId = await command.ExecuteScalarAsync(cancellationToken);

        return lockedSessionId is Guid;
    }

    private static bool IsActiveSessionConflict(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "uq_assessment_session_active_learner_level"
        };

    private static bool IsAttemptConflict(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "uq_question_attempt_assessment_session_question"
        };

    private static string SerializeResponse(QuestionResponse response)
    {
        return response switch
        {
            MultipleChoiceResponse choice => JsonSerializer.Serialize(
                new
                {
                    kind = "multipleChoice",
                    selectedOptionId = choice.SelectedOptionId
                },
                JsonSerializerOptions.Web),
            FillBlankResponse blank => JsonSerializer.Serialize(
                new
                {
                    kind = "fillBlank",
                    submittedText = blank.SubmittedText
                },
                JsonSerializerOptions.Web),
            _ => throw new InvalidOperationException("Unsupported response type.")
        };
    }

    private static PersistentAssessmentSessionDto ToDto(AssessmentSession session)
    {
        var questions = session.AssessmentSessionQuestions
            .OrderBy(question => question.Sequence)
            .Select(question =>
            {
                var snapshot = AssessmentQuestionSnapshotSerializer.Deserialize(question.Snapshot);
                var attempt = question.QuestionAttempt;
                var questionKind = snapshot.QuestionType == QuestionType.MultipleChoice
                    ? QuestionKind.MultipleChoice
                    : QuestionKind.FillBlank;
                var options = snapshot.Configuration.Options?
                    .Select(option => new AssessmentQuestionOptionDto(option.Id, option.Text))
                    .ToList()
                    ?? [];

                return new PersistentAssessmentQuestionDto(
                    question.Id,
                    question.Sequence,
                    questionKind,
                    snapshot.Prompt,
                    options,
                    attempt is not null,
                    attempt?.IsCorrect,
                    attempt?.Score,
                    attempt is null ? null : snapshot.Explanation,
                    snapshot.GrammarTopics.Select(topic => topic.Name).ToList(),
                    snapshot.VocabularyItems?
                        .OrderByDescending(item => item.Weight)
                        .Select(item => new AssessmentVocabularyItemDto(item.Id, item.Lemma, item.Translation))
                        .ToList(),
                    GetCorrectAnswer(snapshot));
            })
            .ToList();

        return new PersistentAssessmentSessionDto(
            session.Id,
            session.LanguageLevelId,
            session.Status,
            session.StartedAtUtc,
            session.CompletedAtUtc,
            questions.Count,
            questions.Count(question => question.IsAnswered),
            questions);
    }

    private static string? GetCorrectAnswer(AssessmentQuestionSnapshot snapshot) =>
        snapshot.QuestionType switch
        {
            QuestionType.MultipleChoice => snapshot.Configuration.Options?
                .SingleOrDefault(option => option.Id == snapshot.Configuration.CorrectOptionId)?.Text,
            QuestionType.FillBlank => snapshot.Configuration.AcceptedAnswers is { Count: > 0 } answers
                ? string.Join(" / ", answers)
                : null,
            _ => null
        };
}
