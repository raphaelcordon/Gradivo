using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class GrammarTopicLevel : AuditableBase
{
    public Guid GrammarTopicId { get; set; }
    public Guid LanguageLevelId { get; set; }
    public LearningStatus LearningStatus { get; set; }
    public decimal? TargetMastery { get; set; }
    public short Priority { get; set; }
    public GrammarTopic GrammarTopic { get; set; } = null!;
    public LanguageLevel LanguageLevel { get; set; } = null!;
}
