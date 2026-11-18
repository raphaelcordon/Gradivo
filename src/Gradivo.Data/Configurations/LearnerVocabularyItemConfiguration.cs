using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class LearnerVocabularyItemConfiguration : IEntityTypeConfiguration<LearnerVocabularyItem>
{
    public void Configure(EntityTypeBuilder<LearnerVocabularyItem> builder)
    {
        builder.ToTable("learner_vocabulary_item");

        builder.HasKey(item => item.Id)
            .HasName("pk_learner_vocabulary_item");

        builder.Property(item => item.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(item => item.LearnerId)
            .HasColumnName("learner_id");

        builder.Property(item => item.VocabularyItemId)
            .HasColumnName("vocabulary_item_id");

        builder.Property(item => item.SelfAssessmentStatus)
            .HasColumnName("self_assessment_status")
            .HasColumnType("smallint")
            .HasConversion<short>();

        builder.Property(item => item.IsPracticePriority)
            .HasColumnName("is_practice_priority");

        builder.Property(item => item.SelfAssessedAtUtc)
            .HasColumnName("self_assessed_at_utc");

        builder.Property(item => item.CreatedAtUtc)
            .HasColumnName("created_at_utc");

        builder.Property(item => item.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasOne(item => item.Learner)
            .WithMany(learner => learner.LearnerVocabularyItems)
            .HasForeignKey(item => item.LearnerId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_learner_vocabulary_item_learner");

        builder.HasOne(item => item.VocabularyItem)
            .WithMany(vocabularyItem => vocabularyItem.LearnerVocabularyItems)
            .HasForeignKey(item => item.VocabularyItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_learner_vocabulary_item_vocabulary_item");

        builder.HasIndex(item => new { item.LearnerId, item.VocabularyItemId })
            .IsUnique()
            .HasDatabaseName("uq_learner_vocabulary_item");

        builder.HasIndex(item => new { item.LearnerId, item.SelfAssessmentStatus })
            .HasDatabaseName("idx_learner_vocabulary_item_learner_status");

        builder.HasIndex(item => new { item.LearnerId, item.IsPracticePriority })
            .HasDatabaseName("idx_learner_vocabulary_item_learner_practice_priority");

        builder.HasIndex(item => item.VocabularyItemId)
            .HasDatabaseName("idx_learner_vocabulary_item_vocabulary_item");
    }
}
