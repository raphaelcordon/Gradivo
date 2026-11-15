using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class VocabularyItemLevelConfiguration : IEntityTypeConfiguration<VocabularyItemLevel>
{
    public void Configure(EntityTypeBuilder<VocabularyItemLevel> builder)
    {
        builder.ToTable("vocabulary_item_level"); builder.HasKey(x => x.Id).HasName("pk_vocabulary_item_level"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.VocabularyItemId).HasColumnName("vocabulary_item_id"); builder.Property(x => x.LanguageLevelId).HasColumnName("language_level_id"); builder.Property(x => x.LearningStatus).HasColumnName("learning_status").HasColumnType("smallint").HasConversion<short>(); builder.Property(x => x.Priority).HasColumnName("priority").HasColumnType("smallint").HasDefaultValue((short)1); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id");
        builder.HasOne(x => x.VocabularyItem).WithMany(x => x.VocabularyItemLevels).HasForeignKey(x => x.VocabularyItemId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_item_level_item"); builder.HasOne(x => x.LanguageLevel).WithMany(x => x.VocabularyItemLevels).HasForeignKey(x => x.LanguageLevelId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_item_level_level"); builder.HasIndex(x => x.LanguageLevelId).HasDatabaseName("idx_vocabulary_item_level_level"); builder.HasIndex(x => new { x.VocabularyItemId, x.LanguageLevelId }).IsUnique().HasDatabaseName("uq_vocabulary_item_level");
    }
}
