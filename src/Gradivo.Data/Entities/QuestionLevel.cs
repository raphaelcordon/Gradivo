using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class QuestionLevel : Base
{
    public Guid QuestionId { get; set; }
    public Guid LanguageLevelId { get; set; }
    public Question Question { get; set; } = null!;
    public LanguageLevel LanguageLevel { get; set; } = null!;
}
