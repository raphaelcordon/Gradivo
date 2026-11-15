using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class GrammarTopicLevelConfiguration : IEntityTypeConfiguration<GrammarTopicLevel>
{
    public void Configure(EntityTypeBuilder<GrammarTopicLevel> builder)
    {
        builder.ToTable("grammar_topic_level"); builder.HasKey(x => x.Id).HasName("pk_grammar_topic_level"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.GrammarTopicId).HasColumnName("grammar_topic_id"); builder.Property(x => x.LanguageLevelId).HasColumnName("language_level_id"); builder.Property(x => x.LearningStatus).HasColumnName("learning_status").HasColumnType("smallint").HasConversion<short>(); builder.Property(x => x.TargetMastery).HasColumnName("target_mastery").HasPrecision(5, 4); builder.Property(x => x.Priority).HasColumnName("priority").HasColumnType("smallint").HasDefaultValue((short)1);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id");
        builder.HasOne(x => x.GrammarTopic).WithMany(x => x.GrammarTopicLevels).HasForeignKey(x => x.GrammarTopicId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grammar_topic_level_topic"); builder.HasOne(x => x.LanguageLevel).WithMany(x => x.GrammarTopicLevels).HasForeignKey(x => x.LanguageLevelId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grammar_topic_level_level");
        builder.HasIndex(x => x.LanguageLevelId).HasDatabaseName("idx_grammar_topic_level_level"); builder.HasIndex(x => new { x.GrammarTopicId, x.LanguageLevelId }).IsUnique().HasDatabaseName("uq_grammar_topic_level");
    }
}
