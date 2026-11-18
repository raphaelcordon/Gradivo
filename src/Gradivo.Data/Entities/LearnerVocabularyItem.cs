using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class LearnerVocabularyItem : Base
{
    public Guid LearnerId { get; set; }
    public Guid VocabularyItemId { get; set; }
    public LearnerVocabularyStatus SelfAssessmentStatus { get; set; }
    public bool IsPracticePriority { get; set; }
    public DateTimeOffset SelfAssessedAtUtc { get; set; }
    public Learner Learner { get; set; } = null!;
    public VocabularyItem VocabularyItem { get; set; } = null!;
}
