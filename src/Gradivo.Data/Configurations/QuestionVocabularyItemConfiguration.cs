using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class QuestionVocabularyItemConfiguration : IEntityTypeConfiguration<QuestionVocabularyItem>
{
    public void Configure(EntityTypeBuilder<QuestionVocabularyItem> builder)
    {
        builder.ToTable("question_vocabulary_item"); builder.HasKey(x => x.Id).HasName("pk_question_vocabulary_item"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.QuestionId).HasColumnName("question_id"); builder.Property(x => x.VocabularyItemId).HasColumnName("vocabulary_item_id"); builder.Property(x => x.Weight).HasColumnName("weight").HasPrecision(5, 4).HasDefaultValue(1m); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.HasOne(x => x.Question).WithMany(x => x.QuestionVocabularyItems).HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_vocabulary_item_question"); builder.HasOne(x => x.VocabularyItem).WithMany(x => x.QuestionVocabularyItems).HasForeignKey(x => x.VocabularyItemId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_vocabulary_item_item"); builder.HasIndex(x => new { x.QuestionId, x.VocabularyItemId }).IsUnique().HasDatabaseName("uq_question_vocabulary_item");
    }
}
