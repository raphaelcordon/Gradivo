using System;
using System.Collections.Generic;
using Gradivo.Domain.Entities;
using Gradivo.Domain.Enums;

namespace Gradivo.Data.Generated.Entities;

public partial class QuestionAttempt : Base
{
    public Guid LearnerId { get; set; }

    public Guid QuestionId { get; set; }

    public string Response { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public decimal Score { get; set; }

    public DateTimeOffset AnsweredAtUtc { get; set; }

    public virtual Learner Learner { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
