using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class AssessmentSessionConfiguration : IEntityTypeConfiguration<AssessmentSession>
{
    public void Configure(EntityTypeBuilder<AssessmentSession> builder)
    {
        builder.ToTable("assessment_session", table =>
        {
            table.HasCheckConstraint("chk_assessment_session_status", "status IN (1, 2, 3)");
            table.HasCheckConstraint(
                "chk_assessment_session_terminal_timestamps",
                "(status = 1 AND completed_at_utc IS NULL AND abandoned_at_utc IS NULL) OR "
                + "(status = 2 AND completed_at_utc IS NOT NULL AND abandoned_at_utc IS NULL "
                + "AND completed_at_utc >= started_at_utc) OR "
                + "(status = 3 AND abandoned_at_utc IS NOT NULL AND completed_at_utc IS NULL "
                + "AND abandoned_at_utc >= started_at_utc)");
        });

        builder.HasKey(x => x.Id).HasName("pk_assessment_session");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearnerId).HasColumnName("learner_id");
        builder.Property(x => x.LanguageLevelId).HasColumnName("language_level_id");
        builder.Property(x => x.Status).HasColumnName("status").HasColumnType("smallint").HasConversion<short>();
        builder.Property(x => x.StartedAtUtc).HasColumnName("started_at_utc");
        builder.Property(x => x.CompletedAtUtc).HasColumnName("completed_at_utc");
        builder.Property(x => x.AbandonedAtUtc).HasColumnName("abandoned_at_utc");
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");

        builder.HasOne(x => x.Learner)
            .WithMany(x => x.AssessmentSessions)
            .HasForeignKey(x => x.LearnerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_assessment_session_learner");
        builder.HasOne(x => x.LanguageLevel)
            .WithMany(x => x.AssessmentSessions)
            .HasForeignKey(x => x.LanguageLevelId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_assessment_session_language_level");

        builder.HasIndex(x => new { x.LearnerId, x.LanguageLevelId })
            .IsUnique()
            .HasFilter("status = 1")
            .HasDatabaseName("uq_assessment_session_active_learner_level");
        builder.HasIndex(x => new { x.LearnerId, x.StartedAtUtc })
            .IsDescending(false, true)
            .HasDatabaseName("idx_assessment_session_learner_started");
        builder.HasIndex(x => new { x.LearnerId, x.LanguageLevelId, x.CompletedAtUtc })
            .IsDescending(false, false, true)
            .HasFilter("status = 2")
            .HasDatabaseName("idx_assessment_session_completed_learner_level");
    }
}
