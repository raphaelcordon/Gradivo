using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class Language : PublishableBase
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public ICollection<LanguageLevel> LanguageLevels { get; } = new List<LanguageLevel>();
    public ICollection<GrammarTopic> GrammarTopics { get; } = new List<GrammarTopic>();
    public ICollection<VocabularyItem> VocabularyItems { get; } = new List<VocabularyItem>();
    public ICollection<VocabularyTopic> VocabularyTopics { get; } = new List<VocabularyTopic>();
    public ICollection<Question> Questions { get; } = new List<Question>();
}
