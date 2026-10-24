using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class GrammarTopic : PublishableBase
{
    public Guid LanguageId { get; set; }

    public Guid? ParentTopicId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public virtual ICollection<GrammarTopicLevel> GrammarTopicLevels { get; set; } = new List<GrammarTopicLevel>();

    public virtual ICollection<GrammarTopic> InverseParentTopic { get; set; } = new List<GrammarTopic>();

    public virtual Language Language { get; set; } = null!;

    public virtual GrammarTopic? ParentTopic { get; set; }

    public virtual ICollection<QuestionGrammarTopic> QuestionGrammarTopics { get; set; } = new List<QuestionGrammarTopic>();
}
