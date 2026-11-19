using Gradivo.Application.Assessments;
using Gradivo.Application.Questions;

namespace Gradivo.Web.Assessment;

public sealed class GuestAssessmentSession(IAssessmentQuestionService questionService)
{
    private readonly List<GuestAssessmentResponse> _responses = [];
    private IReadOnlyList<AssessmentQuestionDto> _questions = [];

    public IReadOnlyList<AssessmentQuestionDto> Questions => _questions;
    public int CurrentIndex { get; private set; }
    public bool IsComplete => _questions.Count > 0 && _responses.Count == _questions.Count;
    public AssessmentQuestionDto? CurrentQuestion =>
        CurrentIndex < _questions.Count ? _questions[CurrentIndex] : null;
    public GuestAssessmentResponse? CurrentResponse => CurrentQuestion is null
        ? null
        : _responses.SingleOrDefault(response => response.QuestionId == CurrentQuestion.Id);

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        var availableQuestions = await questionService.GetGermanA11QuestionsAsync(cancellationToken);
        var questionCount = Math.Min(AssessmentQuestionSelection.QuestionsPerAssessment, availableQuestions.Count);
        var coverageQuestions = availableQuestions
            .Where(question => !string.IsNullOrWhiteSpace(question.GrammarTopic))
            .GroupBy(question => question.GrammarTopic, StringComparer.Ordinal)
            .SelectMany(group => group
                .OrderBy(_ => Random.Shared.Next())
                .Take(AssessmentQuestionSelection.QuestionsPerGrammarTopic))
            .OrderBy(_ => Random.Shared.Next())
            .Take(questionCount)
            .ToList();

        _questions = coverageQuestions
            .Concat(availableQuestions
                .Except(coverageQuestions)
                .OrderBy(_ => Random.Shared.Next())
                .Take(questionCount - coverageQuestions.Count))
            .OrderBy(_ => Random.Shared.Next())
            .ToList();
        _responses.Clear();
        CurrentIndex = 0;
    }

    public async Task SubmitAsync(QuestionResponse response, CancellationToken cancellationToken = default)
    {
        var question = CurrentQuestion
            ?? throw new InvalidOperationException("There is no assessment question to submit.");

        if (CurrentResponse is not null)
        {
            return;
        }

        var evaluation = await questionService.EvaluateAsync(question.Id, response, cancellationToken);
        _responses.Add(new GuestAssessmentResponse(
            question.Id,
            response,
            evaluation.IsCorrect,
            question.GrammarTopic));
    }

    public void MoveNext()
    {
        if (CurrentResponse is null)
        {
            return;
        }

        CurrentIndex++;
    }

    public AssessmentSummary GetSummary()
    {
        var correct = _responses.Count(response => response.IsCorrect);
        var byTopic = _responses
            .Where(response => !string.IsNullOrWhiteSpace(response.GrammarTopic))
            .GroupBy(response => response.GrammarTopic!)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new AssessmentTopicSummary(
                group.Key,
                group.Count(),
                group.Count(response => response.IsCorrect)))
            .ToList();

        return new AssessmentSummary(
            _questions.Count,
            correct,
            _responses.Count - correct,
            _questions.Count == 0 ? 0 : correct * 100 / _questions.Count,
            byTopic);
    }
}

public sealed record GuestAssessmentResponse(
    Guid QuestionId,
    QuestionResponse SubmittedAnswer,
    bool IsCorrect,
    string? GrammarTopic);

public sealed record AssessmentSummary(
    int TotalQuestions,
    int CorrectAnswers,
    int IncorrectAnswers,
    int Percentage,
    IReadOnlyList<AssessmentTopicSummary> Topics);

public sealed record AssessmentTopicSummary(string Topic, int TotalQuestions, int CorrectAnswers);
