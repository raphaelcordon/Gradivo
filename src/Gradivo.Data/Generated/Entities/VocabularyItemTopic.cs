using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class VocabularyItemTopic : Base
{
    public Guid VocabularyItemId { get; set; }

    public Guid VocabularyTopicId { get; set; }

    public virtual VocabularyItem VocabularyItem { get; set; } = null!;

    public virtual VocabularyTopic VocabularyTopic { get; set; } = null!;
}
