using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class VocabularyItem : PublishableBase
{
    public Guid LanguageId { get; set; }

    public string Lemma { get; set; } = null!;

    public PartOfSpeech PartOfSpeech { get; set; }

    public string? Translation { get; set; }

    public string? Notes { get; set; }

    public string LexicalData { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual ICollection<QuestionVocabularyItem> QuestionVocabularyItems { get; set; } = new List<QuestionVocabularyItem>();

    public virtual ICollection<VocabularyItemLevel> VocabularyItemLevels { get; set; } = new List<VocabularyItemLevel>();

    public virtual ICollection<VocabularyItemTopic> VocabularyItemTopics { get; set; } = new List<VocabularyItemTopic>();
}
