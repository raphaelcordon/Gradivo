using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("question"); builder.HasKey(x => x.Id).HasName("pk_question"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.LanguageId).HasColumnName("language_id"); builder.Property<QuestionType>(x => x.QuestionType).HasColumnName("question_type").HasColumnType("smallint").HasConversion<short>(); builder.Property(x => x.Prompt).HasColumnName("prompt").IsRequired(); builder.Property(x => x.Configuration).HasColumnName("configuration").HasColumnType("jsonb").IsRequired(); builder.Property(x => x.Difficulty).HasColumnName("difficulty").HasColumnType("smallint"); builder.Property(x => x.Explanation).HasColumnName("explanation"); builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0);
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.Property(x => x.ArchivedAtUtc).HasColumnName("archived_at_utc"); builder.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id"); builder.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id"); builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(true);
        builder.HasOne(x => x.Language).WithMany(x => x.Questions).HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_language"); builder.HasIndex(x => x.LanguageId).HasDatabaseName("idx_question_language");
    }
}
