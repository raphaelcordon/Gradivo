using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class QuestionGrammarTopic : Base
{
    public Guid QuestionId { get; set; }

    public Guid GrammarTopicId { get; set; }

    public decimal Weight { get; set; }

    public virtual GrammarTopic GrammarTopic { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
