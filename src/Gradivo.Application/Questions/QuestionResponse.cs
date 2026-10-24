namespace Gradivo.Application.Questions;

/// <summary>
/// A learner answer without correctness metadata.
/// </summary>
public abstract record QuestionResponse;

public sealed record MultipleChoiceResponse(Guid? SelectedOptionId) : QuestionResponse;

public sealed record FillBlankResponse(string? SubmittedText) : QuestionResponse;
