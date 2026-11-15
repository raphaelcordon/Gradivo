using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class VocabularyItemConfiguration : IEntityTypeConfiguration<VocabularyItem>
{
    public void Configure(EntityTypeBuilder<VocabularyItem> builder)
    {
        builder.ToTable("vocabulary_item"); builder.HasKey(x => x.Id).HasName("pk_vocabulary_item"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.LanguageId).HasColumnName("language_id"); builder.Property(x => x.Lemma).HasColumnName("lemma").HasMaxLength(250).IsRequired(); builder.Property<PartOfSpeech>(x => x.PartOfSpeech).HasColumnName("part_of_speech").HasColumnType("smallint").HasConversion<short>(); builder.Property(x => x.Translation).HasColumnName("translation").HasMaxLength(500); builder.Property(x => x.Notes).HasColumnName("notes"); builder.Property(x => x.LexicalData).HasColumnName("lexical_data").HasColumnType("jsonb").HasDefaultValueSql("'{}'::jsonb"); builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id"); builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(true);
        builder.HasOne(x => x.Language).WithMany(x => x.VocabularyItems).HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_vocabulary_item_language"); builder.HasIndex(x => x.LanguageId).HasDatabaseName("idx_vocabulary_item_language");
    }
}
