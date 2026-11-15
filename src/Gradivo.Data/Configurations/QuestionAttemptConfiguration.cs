using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class QuestionAttemptConfiguration : IEntityTypeConfiguration<QuestionAttempt>
{
    public void Configure(EntityTypeBuilder<QuestionAttempt> builder)
    {
        builder.ToTable("question_attempt", table =>
            table.HasCheckConstraint("chk_question_attempt_score", "score BETWEEN 0 AND 1"));

        builder.HasKey(x => x.Id).HasName("pk_question_attempt");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.AssessmentSessionQuestionId).HasColumnName("assessment_session_question_id");
        builder.Property(x => x.Response).HasColumnName("response").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.IsCorrect).HasColumnName("is_correct");
        builder.Property(x => x.Score).HasColumnName("score").HasPrecision(5, 4);
        builder.Property(x => x.AnsweredAtUtc).HasColumnName("answered_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");

        builder.HasOne(x => x.AssessmentSessionQuestion)
            .WithOne(x => x.QuestionAttempt)
            .HasForeignKey<QuestionAttempt>(x => x.AssessmentSessionQuestionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_question_attempt_assessment_session_question");

        builder.HasIndex(x => x.AssessmentSessionQuestionId)
            .IsUnique()
            .HasDatabaseName("uq_question_attempt_assessment_session_question");
    }
}
