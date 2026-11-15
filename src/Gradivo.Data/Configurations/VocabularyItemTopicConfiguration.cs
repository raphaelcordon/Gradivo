using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class VocabularyItemTopicConfiguration : IEntityTypeConfiguration<VocabularyItemTopic>
{
    public void Configure(EntityTypeBuilder<VocabularyItemTopic> builder)
    {
        builder.ToTable("vocabulary_item_topic"); builder.HasKey(x => x.Id).HasName("pk_vocabulary_item_topic"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.VocabularyItemId).HasColumnName("vocabulary_item_id"); builder.Property(x => x.VocabularyTopicId).HasColumnName("vocabulary_topic_id"); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.HasOne(x => x.VocabularyItem).WithMany(x => x.VocabularyItemTopics).HasForeignKey(x => x.VocabularyItemId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_item_topic_item"); builder.HasOne(x => x.VocabularyTopic).WithMany(x => x.VocabularyItemTopics).HasForeignKey(x => x.VocabularyTopicId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_item_topic_topic"); builder.HasIndex(x => new { x.VocabularyItemId, x.VocabularyTopicId }).IsUnique().HasDatabaseName("uq_vocabulary_item_topic");
    }
}
