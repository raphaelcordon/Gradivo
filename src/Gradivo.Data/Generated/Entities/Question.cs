using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class Question : PublishableBase
{
    public Guid LanguageId { get; set; }

    public QuestionType QuestionType { get; set; }

    public string Prompt { get; set; } = null!;

    public string Configuration { get; set; } = null!;

    public short? Difficulty { get; set; }

    public string? Explanation { get; set; }

    public int SortOrder { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual ICollection<QuestionAttempt> QuestionAttempts { get; set; } = new List<QuestionAttempt>();

    public virtual ICollection<QuestionGrammarTopic> QuestionGrammarTopics { get; set; } = new List<QuestionGrammarTopic>();

    public virtual ICollection<QuestionLevel> QuestionLevels { get; set; } = new List<QuestionLevel>();

    public virtual ICollection<QuestionVocabularyItem> QuestionVocabularyItems { get; set; } = new List<QuestionVocabularyItem>();
}
