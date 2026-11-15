using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class QuestionGrammarTopic : Base
{
    public Guid QuestionId { get; set; }
    public Guid GrammarTopicId { get; set; }
    public decimal Weight { get; set; }
    public Question Question { get; set; } = null!;
    public GrammarTopic GrammarTopic { get; set; } = null!;
}
