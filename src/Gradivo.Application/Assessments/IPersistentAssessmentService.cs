using Gradivo.Application.Questions;
using Gradivo.Domain.Enums;

namespace Gradivo.Application.Assessments;

public interface IPersistentAssessmentService
{
    Task<PersistentAssessmentSessionDto> StartOrGetActiveAsync(Guid languageLevelId, CancellationToken cancellationToken = default);
    Task<PersistentAssessmentSessionDto?> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PersistentAssessmentSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default);
    Task<PersistentAssessmentSessionDto> AbandonAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<PersistentAssessmentSubmissionDto> SubmitAnswerAsync(Guid sessionId, Guid assignedQuestionId, QuestionResponse response, CancellationToken cancellationToken = default);
}

public sealed record PersistentAssessmentSessionDto(Guid Id, Guid LanguageLevelId, AssessmentSessionStatus Status, DateTimeOffset StartedAtUtc, DateTimeOffset? CompletedAtUtc, int TotalQuestionCount, int AnsweredQuestionCount, IReadOnlyList<PersistentAssessmentQuestionDto> Questions);
public sealed record PersistentAssessmentQuestionDto(Guid Id, int Sequence, QuestionKind Kind, string Prompt, IReadOnlyList<AssessmentQuestionOptionDto> Options, bool IsAnswered, bool? IsCorrect, decimal? Score, string? Explanation, IReadOnlyList<string> GrammarTopics, IReadOnlyList<AssessmentVocabularyItemDto>? VocabularyItems = null, string? CorrectAnswer = null);
public sealed record AssessmentVocabularyItemDto(Guid Id, string Lemma, string Translation);
public sealed record PersistentAssessmentSubmissionDto(Guid AssignedQuestionId, bool AcceptedNow, bool IsCorrect, decimal Score, string? Explanation, AssessmentSessionStatus SessionStatus, bool IsCompleted);
public sealed class PersistentAssessmentNotFoundException() : InvalidOperationException("The requested assessment is unavailable.");
public sealed class PersistentAssessmentTerminalException() : InvalidOperationException("This assessment no longer accepts new answers.");
