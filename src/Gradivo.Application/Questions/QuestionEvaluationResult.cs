using Gradivo.Domain.Enums;

namespace Gradivo.Application.Questions;

public sealed record QuestionEvaluationResult(
    QuestionType QuestionType,
    bool IsCorrect,
    decimal Score);
