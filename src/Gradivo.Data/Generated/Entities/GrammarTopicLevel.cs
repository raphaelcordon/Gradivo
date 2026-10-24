using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class GrammarTopicLevel : AuditableBase
{
    public Guid GrammarTopicId { get; set; }

    public Guid LanguageLevelId { get; set; }

    public LearningStatus LearningStatus { get; set; }

    public decimal? TargetMastery { get; set; }

    public short Priority { get; set; }

    public virtual GrammarTopic GrammarTopic { get; set; } = null!;

    public virtual LanguageLevel LanguageLevel { get; set; } = null!;
}
