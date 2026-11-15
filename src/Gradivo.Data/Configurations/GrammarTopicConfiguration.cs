using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class GrammarTopicConfiguration : IEntityTypeConfiguration<GrammarTopic>
{
    public void Configure(EntityTypeBuilder<GrammarTopic> builder)
    {
        builder.ToTable("grammar_topic"); builder.HasKey(x => x.Id).HasName("pk_grammar_topic"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LanguageId).HasColumnName("language_id"); builder.Property(x => x.ParentTopicId).HasColumnName("parent_topic_id"); builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(100).IsRequired(); builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired(); builder.Property(x => x.Description).HasColumnName("description"); builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id"); builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(true);
        builder.HasOne(x => x.Language).WithMany(x => x.GrammarTopics).HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grammar_topic_language"); builder.HasOne(x => x.ParentTopic).WithMany(x => x.ChildTopics).HasForeignKey(x => x.ParentTopicId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_grammar_topic_parent");
        builder.HasIndex(x => x.LanguageId).HasDatabaseName("idx_grammar_topic_language"); builder.HasIndex(x => x.ParentTopicId).HasDatabaseName("idx_grammar_topic_parent"); builder.HasIndex(x => new { x.LanguageId, x.Code }).IsUnique().HasDatabaseName("uq_grammar_topic_code");
    }
}
