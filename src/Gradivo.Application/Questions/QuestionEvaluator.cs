using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;

namespace Gradivo.Application.Questions;

public sealed class QuestionEvaluator : IQuestionEvaluator
{
    public QuestionEvaluationResult Evaluate(
        QuestionType questionType,
        QuestionConfiguration configuration,
        QuestionResponse response)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(response);

        return questionType switch
        {
            QuestionType.MultipleChoice => EvaluateMultipleChoice(configuration, response),
            QuestionType.FillBlank => EvaluateFillBlank(configuration, response),
            _ => throw new UnsupportedQuestionTypeException(questionType)
        };
    }

    private static QuestionEvaluationResult EvaluateMultipleChoice(
        QuestionConfiguration configuration,
        QuestionResponse response)
    {
        var options = configuration.Options;
        if (options is null || options.Count < 2)
        {
            throw new InvalidQuestionConfigurationException(
                "Multiple-choice questions require at least two options.");
        }

        if (options.Any(option => option is null || string.IsNullOrWhiteSpace(option.Text)))
        {
            throw new InvalidQuestionConfigurationException(
                "Multiple-choice options must have nonempty text.");
        }

        if (options.Select(option => option.Id).Distinct().Count() != options.Count)
        {
            throw new InvalidQuestionConfigurationException(
                "Multiple-choice option identifiers must be unique.");
        }

        if (configuration.CorrectOptionId is not Guid correctOptionId)
        {
            throw new InvalidQuestionConfigurationException(
                "Multiple-choice questions require a correct option identifier.");
        }

        if (options.All(option => option.Id != correctOptionId))
        {
            throw new InvalidQuestionConfigurationException(
                "The configured correct option identifier must reference an option.");
        }

        if (response is not MultipleChoiceResponse multipleChoiceResponse)
        {
            throw new InvalidQuestionResponseException(
                "Multiple-choice questions require a selected option response.");
        }

        if (multipleChoiceResponse.SelectedOptionId is not Guid selectedOptionId)
        {
            throw new InvalidQuestionResponseException(
                "A multiple-choice response must select an option.");
        }

        if (options.All(option => option.Id != selectedOptionId))
        {
            throw new InvalidQuestionResponseException(
                "The selected option identifier is not available for this question.");
        }

        return Result(QuestionType.MultipleChoice, selectedOptionId == correctOptionId);
    }

    private static QuestionEvaluationResult EvaluateFillBlank(
        QuestionConfiguration configuration,
        QuestionResponse response)
    {
        var acceptedAnswers = configuration.AcceptedAnswers;
        if (acceptedAnswers is null || acceptedAnswers.Count == 0)
        {
            throw new InvalidQuestionConfigurationException(
                "Fill-in-the-blank questions require at least one accepted answer.");
        }

        if (acceptedAnswers.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidQuestionConfigurationException(
                "Fill-in-the-blank accepted answers must not be empty or whitespace.");
        }

        if (response is not FillBlankResponse fillBlankResponse)
        {
            throw new InvalidQuestionResponseException(
                "Fill-in-the-blank questions require a text response.");
        }

        if (fillBlankResponse.SubmittedText is null)
        {
            throw new InvalidQuestionResponseException(
                "A fill-in-the-blank response must contain text.");
        }

        var comparison = configuration.CaseSensitive
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;
        var submittedText = fillBlankResponse.SubmittedText.Trim();
        var isCorrect = acceptedAnswers.Any(answer =>
            string.Equals(submittedText, answer.Trim(), comparison));

        return Result(QuestionType.FillBlank, isCorrect);
    }

    private static QuestionEvaluationResult Result(QuestionType questionType, bool isCorrect) =>
        new(questionType, isCorrect, isCorrect ? 1m : 0m);
}
