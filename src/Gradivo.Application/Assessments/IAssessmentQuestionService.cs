using Gradivo.Application.Questions;

namespace Gradivo.Application.Assessments;

public interface IAssessmentQuestionService
{
    Task<IReadOnlyList<AssessmentQuestionDto>> GetGermanA11QuestionsAsync(
        CancellationToken cancellationToken = default);

    Task<AssessmentAnswerResult> EvaluateAsync(
        Guid questionId,
        QuestionResponse response,
        CancellationToken cancellationToken = default);
}

public sealed record AssessmentQuestionDto(
    Guid Id,
    QuestionKind Kind,
    string Prompt,
    string? Explanation,
    string? GrammarTopic,
    IReadOnlyList<AssessmentQuestionOptionDto> Options,
    AssessmentVocabularyItemDto? VocabularyItem = null);

public sealed record AssessmentQuestionOptionDto(Guid Id, string Text);

public enum QuestionKind
{
    MultipleChoice,
    FillBlank
}

public sealed record AssessmentAnswerResult(bool IsCorrect);
