using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class LearnerLanguage : Base
{
    public Guid LearnerId { get; set; }

    public Guid LanguageId { get; set; }

    public Guid? TargetLevelId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Learner Learner { get; set; } = null!;

    public virtual LanguageLevel? TargetLevel { get; set; }
}
