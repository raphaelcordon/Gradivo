using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Entities;

public sealed class LanguageLevel : PublishableBase
{
    public Guid LanguageId { get; set; }
    public string Code { get; set; } = string.Empty;
    public CefrLevel CefrLevel { get; set; }
    public int Sequence { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public Language Language { get; set; } = null!;
    public ICollection<GrammarTopicLevel> GrammarTopicLevels { get; } = new List<GrammarTopicLevel>();
    public ICollection<VocabularyItemLevel> VocabularyItemLevels { get; } = new List<VocabularyItemLevel>();
    public ICollection<QuestionLevel> QuestionLevels { get; } = new List<QuestionLevel>();
    public ICollection<LearnerLanguage> TargetLearnerLanguages { get; } = new List<LearnerLanguage>();
    public ICollection<AssessmentSession> AssessmentSessions { get; } = new List<AssessmentSession>();
}
