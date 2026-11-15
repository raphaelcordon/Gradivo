using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class GrammarTopic : PublishableBase
{
    public Guid LanguageId { get; set; }
    public Guid? ParentTopicId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public Language Language { get; set; } = null!;
    public GrammarTopic? ParentTopic { get; set; }
    public ICollection<GrammarTopic> ChildTopics { get; } = new List<GrammarTopic>();
    public ICollection<GrammarTopicLevel> GrammarTopicLevels { get; } = new List<GrammarTopicLevel>();
    public ICollection<QuestionGrammarTopic> QuestionGrammarTopics { get; } = new List<QuestionGrammarTopic>();
}
