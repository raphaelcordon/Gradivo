using Gradivo.Data.Generated.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Data.Generated;

public partial class GradivoDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LanguageLevel>()
            .Property(entity => entity.CefrLevel)
            .HasConversion<short>()
            .HasColumnType("smallint");

        modelBuilder.Entity<GrammarTopicLevel>()
            .Property(entity => entity.LearningStatus)
            .HasConversion<short>()
            .HasColumnType("smallint");

        modelBuilder.Entity<VocabularyItem>()
            .Property(entity => entity.PartOfSpeech)
            .HasConversion<short>()
            .HasColumnType("smallint");

        modelBuilder.Entity<VocabularyItemLevel>()
            .Property(entity => entity.LearningStatus)
            .HasConversion<short>()
            .HasColumnType("smallint");

        modelBuilder.Entity<Question>()
            .Property(entity => entity.QuestionType)
            .HasConversion<short>()
            .HasColumnType("smallint");
    }
}
