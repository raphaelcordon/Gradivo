using Gradivo.Application.Questions;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;
using Xunit;

namespace Gradivo.Application.UnitTests;

public sealed class QuestionEvaluatorTests
{
    private readonly IQuestionEvaluator evaluator = new QuestionEvaluator();

    [Fact]
    public void Multiple_choice_returns_one_for_the_configured_correct_option()
    {
        var configuration = MultipleChoiceConfiguration();

        var result = evaluator.Evaluate(
            QuestionType.MultipleChoice,
            configuration,
            new MultipleChoiceResponse(CorrectOptionId));

        Assert.True(result.IsCorrect);
        Assert.Equal(1m, result.Score);
        Assert.Equal(QuestionType.MultipleChoice, result.QuestionType);
    }

    [Fact]
    public void Multiple_choice_returns_zero_for_a_valid_incorrect_option()
    {
        var result = evaluator.Evaluate(
            QuestionType.MultipleChoice,
            MultipleChoiceConfiguration(),
            new MultipleChoiceResponse(IncorrectOptionId));

        Assert.False(result.IsCorrect);
        Assert.Equal(0m, result.Score);
    }

    [Fact]
    public void Multiple_choice_rejects_missing_or_unknown_selected_options()
    {
        var configuration = MultipleChoiceConfiguration();

        Assert.Throws<InvalidQuestionResponseException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice, configuration, new MultipleChoiceResponse(null)));
        Assert.Throws<InvalidQuestionResponseException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice, configuration, new MultipleChoiceResponse(Guid.CreateVersion7())));
    }

    [Fact]
    public void Multiple_choice_rejects_a_text_response()
    {
        Assert.Throws<InvalidQuestionResponseException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            MultipleChoiceConfiguration(),
            new FillBlankResponse("ich")));
    }

    [Fact]
    public void Multiple_choice_requires_a_correct_option_present_in_at_least_two_unique_nonempty_options()
    {
        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            new QuestionConfiguration
            {
                Options = [Option(CorrectOptionId, "ich"), Option(IncorrectOptionId, "du")]
            },
            new MultipleChoiceResponse(CorrectOptionId)));

        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            new QuestionConfiguration
            {
                Options = [Option(CorrectOptionId, "ich")],
                CorrectOptionId = CorrectOptionId
            },
            new MultipleChoiceResponse(CorrectOptionId)));

        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            new QuestionConfiguration
            {
                Options = [Option(CorrectOptionId, "ich"), Option(CorrectOptionId, "du")],
                CorrectOptionId = CorrectOptionId
            },
            new MultipleChoiceResponse(CorrectOptionId)));

        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            new QuestionConfiguration
            {
                Options = [Option(CorrectOptionId, " "), Option(IncorrectOptionId, "du")],
                CorrectOptionId = CorrectOptionId
            },
            new MultipleChoiceResponse(CorrectOptionId)));

        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.MultipleChoice,
            new QuestionConfiguration
            {
                Options = [Option(CorrectOptionId, "ich"), Option(IncorrectOptionId, "du")],
                CorrectOptionId = Guid.CreateVersion7()
            },
            new MultipleChoiceResponse(CorrectOptionId)));
    }

    [Fact]
    public void Fill_blank_returns_one_for_an_exact_answer_and_zero_for_an_incorrect_answer()
    {
        var configuration = FillBlankConfiguration("bin");

        var correct = evaluator.Evaluate(QuestionType.FillBlank, configuration, new FillBlankResponse("bin"));
        var incorrect = evaluator.Evaluate(QuestionType.FillBlank, configuration, new FillBlankResponse("bist"));

        Assert.True(correct.IsCorrect);
        Assert.Equal(1m, correct.Score);
        Assert.False(incorrect.IsCorrect);
        Assert.Equal(0m, incorrect.Score);
    }

    [Fact]
    public void Fill_blank_accepts_any_configured_alternative()
    {
        var result = evaluator.Evaluate(
            QuestionType.FillBlank,
            FillBlankConfiguration("nein", "Nein"),
            new FillBlankResponse("Nein"));

        Assert.True(result.IsCorrect);
    }

    [Fact]
    public void Fill_blank_trims_only_outer_whitespace()
    {
        var configuration = FillBlankConfiguration("ich heiße");

        Assert.True(evaluator.Evaluate(
            QuestionType.FillBlank, configuration, new FillBlankResponse("  ich heiße  ")).IsCorrect);
        Assert.False(evaluator.Evaluate(
            QuestionType.FillBlank, configuration, new FillBlankResponse("ich  heiße")).IsCorrect);
    }

    [Fact]
    public void Fill_blank_preserves_punctuation_umlauts_and_sharp_s()
    {
        var configuration = FillBlankConfiguration("Grüß Gott!");

        Assert.True(evaluator.Evaluate(
            QuestionType.FillBlank, configuration, new FillBlankResponse("Grüß Gott!")).IsCorrect);
        Assert.False(evaluator.Evaluate(
            QuestionType.FillBlank, configuration, new FillBlankResponse("Gruss Gott!")).IsCorrect);
        Assert.False(evaluator.Evaluate(
            QuestionType.FillBlank, configuration, new FillBlankResponse("Grüß Gott")).IsCorrect);
    }

    [Fact]
    public void Fill_blank_honours_case_sensitivity_with_ordinal_comparison()
    {
        var caseSensitive = FillBlankConfiguration("Haus", caseSensitive: true);
        var caseInsensitive = FillBlankConfiguration("Haus", caseSensitive: false);

        Assert.True(evaluator.Evaluate(
            QuestionType.FillBlank, caseSensitive, new FillBlankResponse("Haus")).IsCorrect);
        Assert.False(evaluator.Evaluate(
            QuestionType.FillBlank, caseSensitive, new FillBlankResponse("haus")).IsCorrect);
        Assert.True(evaluator.Evaluate(
            QuestionType.FillBlank, caseInsensitive, new FillBlankResponse("haus")).IsCorrect);
    }

    [Fact]
    public void Fill_blank_rejects_empty_answers_and_missing_or_incompatible_responses()
    {
        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.FillBlank, new QuestionConfiguration { AcceptedAnswers = [] }, new FillBlankResponse("ich")));
        Assert.Throws<InvalidQuestionConfigurationException>(() => evaluator.Evaluate(
            QuestionType.FillBlank, FillBlankConfiguration(" "), new FillBlankResponse("ich")));
        Assert.Throws<InvalidQuestionResponseException>(() => evaluator.Evaluate(
            QuestionType.FillBlank, FillBlankConfiguration("ich"), new FillBlankResponse(null)));
        Assert.Throws<InvalidQuestionResponseException>(() => evaluator.Evaluate(
            QuestionType.FillBlank, FillBlankConfiguration("ich"), new MultipleChoiceResponse(CorrectOptionId)));
    }

    [Theory]
    [InlineData(QuestionType.FreeText)]
    [InlineData(QuestionType.Translation)]
    public void Unsupported_question_types_throw_explicitly(QuestionType questionType)
    {
        Assert.Throws<UnsupportedQuestionTypeException>(() => evaluator.Evaluate(
            questionType,
            new QuestionConfiguration(),
            new FillBlankResponse("answer")));
    }

    [Fact]
    public void Evaluation_does_not_mutate_the_configuration_or_response()
    {
        var configuration = MultipleChoiceConfiguration();
        var response = new MultipleChoiceResponse(IncorrectOptionId);
        var originalOptions = configuration.Options!.Select(option => (option.Id, option.Text)).ToArray();

        evaluator.Evaluate(QuestionType.MultipleChoice, configuration, response);

        Assert.Equal(originalOptions, configuration.Options!.Select(option => (option.Id, option.Text)));
        Assert.Equal(IncorrectOptionId, response.SelectedOptionId);
    }

    private static readonly Guid CorrectOptionId = Guid.Parse("019a6c00-0002-7000-8000-000000000001");
    private static readonly Guid IncorrectOptionId = Guid.Parse("019a6c00-0002-7000-8000-000000000002");

    private static QuestionConfiguration MultipleChoiceConfiguration() => new()
    {
        Options = [Option(CorrectOptionId, "ich"), Option(IncorrectOptionId, "du")],
        CorrectOptionId = CorrectOptionId
    };

    private static QuestionConfiguration FillBlankConfiguration(
        string acceptedAnswer,
        string? alternativeAnswer = null,
        bool caseSensitive = true) => new()
    {
        AcceptedAnswers = alternativeAnswer is null ? [acceptedAnswer] : [acceptedAnswer, alternativeAnswer],
        CaseSensitive = caseSensitive
    };

    private static QuestionOption Option(Guid id, string text) => new() { Id = id, Text = text };
}
