using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class VocabularyTopic : PublishableBase
{
    public Guid LanguageId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public Language Language { get; set; } = null!;
    public ICollection<VocabularyItemTopic> VocabularyItemTopics { get; } = new List<VocabularyItemTopic>();
}
