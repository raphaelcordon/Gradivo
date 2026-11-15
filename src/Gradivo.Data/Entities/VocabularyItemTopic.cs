using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class VocabularyItemTopic : Base
{
    public Guid VocabularyItemId { get; set; }
    public Guid VocabularyTopicId { get; set; }
    public VocabularyItem VocabularyItem { get; set; } = null!;
    public VocabularyTopic VocabularyTopic { get; set; } = null!;
}
