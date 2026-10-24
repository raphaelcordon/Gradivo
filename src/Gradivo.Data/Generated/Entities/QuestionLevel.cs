using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class QuestionLevel : Base
{
    public Guid QuestionId { get; set; }

    public Guid LanguageLevelId { get; set; }

    public virtual LanguageLevel LanguageLevel { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
