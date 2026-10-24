using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class VocabularyTopic : PublishableBase
{
    public Guid LanguageId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual ICollection<VocabularyItemTopic> VocabularyItemTopics { get; set; } = new List<VocabularyItemTopic>();
}
