using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class QuestionVocabularyItem : Base
{
    public Guid QuestionId { get; set; }
    public Guid VocabularyItemId { get; set; }
    public decimal Weight { get; set; }
    public Question Question { get; set; } = null!;
    public VocabularyItem VocabularyItem { get; set; } = null!;
}
