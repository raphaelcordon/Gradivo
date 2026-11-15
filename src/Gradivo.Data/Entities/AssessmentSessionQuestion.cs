using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class AssessmentSessionQuestion : Base
{
    public Guid AssessmentSessionId { get; set; }
    public Guid? SourceQuestionId { get; set; }
    public int Sequence { get; set; }
    public string Snapshot { get; set; } = string.Empty;
    public AssessmentSession AssessmentSession { get; set; } = null!;
    public Question? SourceQuestion { get; set; }
    public QuestionAttempt? QuestionAttempt { get; set; }
}
