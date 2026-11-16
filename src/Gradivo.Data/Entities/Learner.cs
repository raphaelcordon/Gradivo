using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class Learner : ArchivableBase
{
    public string DisplayName { get; set; } = string.Empty;
    public Guid? IdentityUserId { get; set; }
    public ICollection<LearnerLanguage> LearnerLanguages { get; } = new List<LearnerLanguage>();
    public ICollection<AssessmentSession> AssessmentSessions { get; } = new List<AssessmentSession>();
    public ICollection<LearnerVocabularyItem> LearnerVocabularyItems { get; } = new List<LearnerVocabularyItem>();
}
