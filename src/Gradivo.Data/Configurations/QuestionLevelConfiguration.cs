using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class QuestionLevelConfiguration : IEntityTypeConfiguration<QuestionLevel>
{
    public void Configure(EntityTypeBuilder<QuestionLevel> builder)
    {
        builder.ToTable("question_level"); builder.HasKey(x => x.Id).HasName("pk_question_level"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.QuestionId).HasColumnName("question_id"); builder.Property(x => x.LanguageLevelId).HasColumnName("language_level_id"); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc"); builder.HasOne(x => x.Question).WithMany(x => x.QuestionLevels).HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_level_question"); builder.HasOne(x => x.LanguageLevel).WithMany(x => x.QuestionLevels).HasForeignKey(x => x.LanguageLevelId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_level_level"); builder.HasIndex(x => x.LanguageLevelId).HasDatabaseName("idx_question_level_level"); builder.HasIndex(x => new { x.QuestionId, x.LanguageLevelId }).IsUnique().HasDatabaseName("uq_question_level");
    }
}
