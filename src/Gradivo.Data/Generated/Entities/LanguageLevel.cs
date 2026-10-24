using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class LanguageLevel : PublishableBase
{
    public Guid LanguageId { get; set; }

    public string Code { get; set; } = null!;

    public CefrLevel CefrLevel { get; set; }

    public int Sequence { get; set; }

    public string DisplayName { get; set; } = null!;

    public virtual ICollection<GrammarTopicLevel> GrammarTopicLevels { get; set; } = new List<GrammarTopicLevel>();

    public virtual Language Language { get; set; } = null!;

    public virtual ICollection<LearnerLanguage> LearnerLanguages { get; set; } = new List<LearnerLanguage>();

    public virtual ICollection<QuestionLevel> QuestionLevels { get; set; } = new List<QuestionLevel>();

    public virtual ICollection<VocabularyItemLevel> VocabularyItemLevels { get; set; } = new List<VocabularyItemLevel>();
}
