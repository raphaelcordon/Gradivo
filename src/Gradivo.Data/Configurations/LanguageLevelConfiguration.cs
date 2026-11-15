using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class LanguageLevelConfiguration : IEntityTypeConfiguration<LanguageLevel>
{
    public void Configure(EntityTypeBuilder<LanguageLevel> builder)
    {
        builder.ToTable("language_level");

        builder.HasKey(x => x.Id)
            .HasName("pk_language_level");

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.LanguageId)
            .HasColumnName("language_id")
            .IsRequired();

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CefrLevel)
            .HasColumnName("cefr_level")
            .HasColumnType("smallint")
            .HasConversion<short>();

        builder.Property(x => x.Sequence)
            .HasColumnName("sequence");

        builder.Property(x => x.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc");

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.Property(x => x.ArchivedAtUtc)
            .HasColumnName("archived_at_utc");

        builder.Property(x => x.CreatedByUserId)
            .HasColumnName("created_by_user_id");

        builder.Property(x => x.UpdatedByUserId)
            .HasColumnName("updated_by_user_id");

        builder.Property(x => x.IsPublished)
            .HasColumnName("is_published")
            .HasDefaultValue(true);

        builder.HasOne(x => x.Language)
            .WithMany(x => x.LanguageLevels)
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_language_level_language");

        builder.HasIndex(x => x.LanguageId)
            .HasDatabaseName("idx_language_level_language");

        builder.HasIndex(x => new { x.LanguageId, x.Code })
            .IsUnique()
            .HasDatabaseName("uq_language_level_code");

        builder.HasIndex(x => new { x.LanguageId, x.Sequence })
            .IsUnique()
            .HasDatabaseName("uq_language_level_sequence");
    }
}
