using System.Text.Json;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class VocabularyItem : PublishableBase
{
    public Guid LanguageId { get; set; }
    public string Lemma { get; set; } = string.Empty;
    public PartOfSpeech PartOfSpeech { get; set; }
    public string? Translation { get; set; }
    public string? Notes { get; set; }
    public string LexicalData { get; set; } = "{}";
    public int SortOrder { get; set; }
    public Language Language { get; set; } = null!;
    public ICollection<VocabularyItemTopic> VocabularyItemTopics { get; } = new List<VocabularyItemTopic>();
    public ICollection<VocabularyItemLevel> VocabularyItemLevels { get; } = new List<VocabularyItemLevel>();
    public ICollection<QuestionVocabularyItem> QuestionVocabularyItems { get; } = new List<QuestionVocabularyItem>();
    public ICollection<LearnerVocabularyItem> LearnerVocabularyItems { get; } = new List<LearnerVocabularyItem>();

    public JsonElement GetLexicalData()
    {
        using var document = JsonDocument.Parse(LexicalData);
        return document.RootElement.Clone();
    }

    public void SetLexicalData(JsonElement lexicalData) => LexicalData = lexicalData.GetRawText();
}
