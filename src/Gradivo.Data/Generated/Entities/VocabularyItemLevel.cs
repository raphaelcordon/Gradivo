using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class VocabularyItemLevel : AuditableBase
{
    public Guid VocabularyItemId { get; set; }

    public Guid LanguageLevelId { get; set; }

    public LearningStatus LearningStatus { get; set; }

    public short Priority { get; set; }

    public virtual LanguageLevel LanguageLevel { get; set; } = null!;

    public virtual VocabularyItem VocabularyItem { get; set; } = null!;
}
