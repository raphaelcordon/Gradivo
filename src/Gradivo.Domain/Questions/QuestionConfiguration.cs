namespace Gradivo.Domain.Questions;

public sealed class QuestionConfiguration
{
    public List<QuestionOption>? Options { get; set; }

    public Guid? CorrectOptionId { get; set; }

    public List<string>? AcceptedAnswers { get; set; }

    public bool CaseSensitive { get; set; }
}

public sealed class QuestionOption
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Text { get; set; } = string.Empty;
}
