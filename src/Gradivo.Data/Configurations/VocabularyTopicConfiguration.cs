using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class VocabularyTopicConfiguration : IEntityTypeConfiguration<VocabularyTopic>
{
    public void Configure(EntityTypeBuilder<VocabularyTopic> builder)
    {
        builder.ToTable("vocabulary_topic"); builder.HasKey(x => x.Id).HasName("pk_vocabulary_topic"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.LanguageId).HasColumnName("language_id"); builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(100).IsRequired(); builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired(); builder.Property(x => x.Description).HasColumnName("description"); builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id"); builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(true);
        builder.HasOne(x => x.Language).WithMany(x => x.VocabularyTopics).HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_topic_language"); builder.HasIndex(x => x.LanguageId).HasDatabaseName("idx_vocabulary_topic_language"); builder.HasIndex(x => new { x.LanguageId, x.Code }).IsUnique().HasDatabaseName("uq_vocabulary_topic_code");
    }
}
