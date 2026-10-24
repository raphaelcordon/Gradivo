using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class QuestionVocabularyItem : Base
{
    public Guid QuestionId { get; set; }

    public Guid VocabularyItemId { get; set; }

    public decimal Weight { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual VocabularyItem VocabularyItem { get; set; } = null!;
}
