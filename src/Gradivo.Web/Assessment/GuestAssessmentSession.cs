using Gradivo.Application.Assessments;
using Gradivo.Application.Questions;

namespace Gradivo.Web.Assessment;

public sealed class GuestAssessmentSession(IAssessmentQuestionService questionService)
{
    private readonly List<GuestAssessmentResponse> responses = [];
    private IReadOnlyList<AssessmentQuestionDto> questions = [];

    public IReadOnlyList<AssessmentQuestionDto> Questions => questions;
    public int CurrentIndex { get; private set; }
    public bool IsComplete => questions.Count > 0 && responses.Count == questions.Count;
    public AssessmentQuestionDto? CurrentQuestion =>
        CurrentIndex < questions.Count ? questions[CurrentIndex] : null;
    public GuestAssessmentResponse? CurrentResponse => CurrentQuestion is null
        ? null
        : responses.SingleOrDefault(response => response.QuestionId == CurrentQuestion.Id);

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        questions = await questionService.GetGermanA11QuestionsAsync(cancellationToken);
        responses.Clear();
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
        responses.Add(new GuestAssessmentResponse(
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
        var correct = responses.Count(response => response.IsCorrect);
        var byTopic = responses
            .Where(response => !string.IsNullOrWhiteSpace(response.GrammarTopic))
            .GroupBy(response => response.GrammarTopic!)
            .OrderBy(group => group.Key)
            .Select(group => new AssessmentTopicSummary(
                group.Key,
                group.Count(),
                group.Count(response => response.IsCorrect)))
            .ToList();

        return new AssessmentSummary(
            questions.Count,
            correct,
            responses.Count - correct,
            questions.Count == 0 ? 0 : correct * 100 / questions.Count,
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
