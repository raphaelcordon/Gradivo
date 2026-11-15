using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class LearnerLanguageConfiguration : IEntityTypeConfiguration<LearnerLanguage>
{
    public void Configure(EntityTypeBuilder<LearnerLanguage> builder)
    {
        builder.ToTable("learner_language"); builder.HasKey(x => x.Id).HasName("pk_learner_language"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearnerId).HasColumnName("learner_id"); builder.Property(x => x.LanguageId).HasColumnName("language_id"); builder.Property(x => x.TargetLevelId).HasColumnName("target_level_id"); builder.Property(x => x.IsPrimary).HasColumnName("is_primary").HasDefaultValue(false); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.HasOne(x => x.Learner).WithMany(x => x.LearnerLanguages).HasForeignKey(x => x.LearnerId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_learner_language_learner"); builder.HasOne(x => x.Language).WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_learner_language_language"); builder.HasOne(x => x.TargetLevel).WithMany(x => x.TargetLearnerLanguages).HasForeignKey(x => x.TargetLevelId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_learner_language_target_level");
        builder.HasIndex(x => new { x.LearnerId, x.LanguageId }).IsUnique().HasDatabaseName("uq_learner_language");
    }
}
