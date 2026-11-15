using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class AssessmentSessionQuestionConfiguration : IEntityTypeConfiguration<AssessmentSessionQuestion>
{
    public void Configure(EntityTypeBuilder<AssessmentSessionQuestion> builder)
    {
        builder.ToTable("assessment_session_question", table =>
        {
            table.HasCheckConstraint("chk_assessment_session_question_sequence", "sequence > 0");
            table.HasCheckConstraint("chk_assessment_session_question_snapshot", "jsonb_typeof(snapshot) = 'object'");
        });

        builder.HasKey(x => x.Id).HasName("pk_assessment_session_question");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.AssessmentSessionId).HasColumnName("assessment_session_id");
        builder.Property(x => x.SourceQuestionId).HasColumnName("source_question_id");
        builder.Property(x => x.Sequence).HasColumnName("sequence");
        builder.Property(x => x.Snapshot).HasColumnName("snapshot").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Ignore(x => x.UpdatedAtUtc);

        builder.HasOne(x => x.AssessmentSession)
            .WithMany(x => x.AssessmentSessionQuestions)
            .HasForeignKey(x => x.AssessmentSessionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_assessment_session_question_session");
        builder.HasOne(x => x.SourceQuestion)
            .WithMany(x => x.SourceAssessmentSessionQuestions)
            .HasForeignKey(x => x.SourceQuestionId)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName("fk_assessment_session_question_source_question");

        builder.HasIndex(x => new { x.AssessmentSessionId, x.Sequence })
            .IsUnique()
            .HasDatabaseName("uq_assessment_session_question_sequence");
    }
}
