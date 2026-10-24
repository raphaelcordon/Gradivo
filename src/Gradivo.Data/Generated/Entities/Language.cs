using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class Language : PublishableBase
{
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual ICollection<GrammarTopic> GrammarTopics { get; set; } = new List<GrammarTopic>();

    public virtual ICollection<LanguageLevel> LanguageLevels { get; set; } = new List<LanguageLevel>();

    public virtual ICollection<LearnerLanguage> LearnerLanguages { get; set; } = new List<LearnerLanguage>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<VocabularyItem> VocabularyItems { get; set; } = new List<VocabularyItem>();

    public virtual ICollection<VocabularyTopic> VocabularyTopics { get; set; } = new List<VocabularyTopic>();
}
