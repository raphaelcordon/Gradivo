using System.Text.Json;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;

namespace Gradivo.Data.Entities;

public sealed class Question : PublishableBase
{
    public Guid LanguageId { get; set; }
    public QuestionType QuestionType { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string Configuration { get; set; } = string.Empty;
    public short? Difficulty { get; set; }
    public string? Explanation { get; set; }
    public int SortOrder { get; set; }
    public Language Language { get; set; } = null!;
    public ICollection<QuestionLevel> QuestionLevels { get; } = new List<QuestionLevel>();
    public ICollection<QuestionGrammarTopic> QuestionGrammarTopics { get; } = new List<QuestionGrammarTopic>();
    public ICollection<QuestionVocabularyItem> QuestionVocabularyItems { get; } = new List<QuestionVocabularyItem>();
    public ICollection<AssessmentSessionQuestion> SourceAssessmentSessionQuestions { get; } = new List<AssessmentSessionQuestion>();

    public QuestionConfiguration GetQuestionConfiguration() =>
        JsonSerializer.Deserialize<QuestionConfiguration>(Configuration, JsonSerializerOptions.Web)
        ?? throw new InvalidOperationException("Question configuration JSON cannot be null.");

    public void SetQuestionConfiguration(QuestionConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        Configuration = JsonSerializer.Serialize(configuration, JsonSerializerOptions.Web);
    }
}
