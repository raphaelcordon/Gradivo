using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class VocabularyItemLevel : AuditableBase
{
    public Guid VocabularyItemId { get; set; }
    public Guid LanguageLevelId { get; set; }
    public LearningStatus LearningStatus { get; set; }
    public short Priority { get; set; }
    public VocabularyItem VocabularyItem { get; set; } = null!;
    public LanguageLevel LanguageLevel { get; set; } = null!;
}
