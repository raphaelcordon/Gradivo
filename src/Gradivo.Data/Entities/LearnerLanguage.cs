using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class LearnerLanguage : Base
{
    public Guid LearnerId { get; set; }
    public Guid LanguageId { get; set; }
    public Guid? TargetLevelId { get; set; }
    public bool IsPrimary { get; set; }
    public Learner Learner { get; set; } = null!;
    public Language Language { get; set; } = null!;
    public LanguageLevel? TargetLevel { get; set; }
}
