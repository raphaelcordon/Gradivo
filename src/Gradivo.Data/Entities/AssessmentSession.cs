using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class AssessmentSession : Base
{
    public Guid LearnerId { get; set; }
    public Guid LanguageLevelId { get; set; }
    public AssessmentSessionStatus Status { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public DateTimeOffset? AbandonedAtUtc { get; set; }
    public Learner Learner { get; set; } = null!;
    public LanguageLevel LanguageLevel { get; set; } = null!;
    public ICollection<AssessmentSessionQuestion> AssessmentSessionQuestions { get; } = new List<AssessmentSessionQuestion>();
}
