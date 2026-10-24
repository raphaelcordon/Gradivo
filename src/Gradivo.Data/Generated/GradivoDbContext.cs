using System;
using System.Collections.Generic;
using Gradivo.Data.Generated.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Data.Generated;

public partial class GradivoDbContext : DbContext
{
    public GradivoDbContext(DbContextOptions<GradivoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<GrammarTopic> GrammarTopics { get; set; }

    public virtual DbSet<GrammarTopicLevel> GrammarTopicLevels { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageLevel> LanguageLevels { get; set; }

    public virtual DbSet<Learner> Learners { get; set; }

    public virtual DbSet<LearnerLanguage> LearnerLanguages { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionAttempt> QuestionAttempts { get; set; }

    public virtual DbSet<QuestionGrammarTopic> QuestionGrammarTopics { get; set; }

    public virtual DbSet<QuestionLevel> QuestionLevels { get; set; }

    public virtual DbSet<QuestionVocabularyItem> QuestionVocabularyItems { get; set; }

    public virtual DbSet<VocabularyItem> VocabularyItems { get; set; }

    public virtual DbSet<VocabularyItemLevel> VocabularyItemLevels { get; set; }

    public virtual DbSet<VocabularyItemTopic> VocabularyItemTopics { get; set; }

    public virtual DbSet<VocabularyTopic> VocabularyTopics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GrammarTopic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_grammar_topic");

            entity.ToTable("grammar_topic");

            entity.HasIndex(e => e.LanguageId, "idx_grammar_topic_language");

            entity.HasIndex(e => e.ParentTopicId, "idx_grammar_topic_parent");

            entity.HasIndex(e => new { e.LanguageId, e.Code }, "uq_grammar_topic_code").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.ParentTopicId).HasColumnName("parent_topic_id");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Language).WithMany(p => p.GrammarTopics)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_grammar_topic_language");

            entity.HasOne(d => d.ParentTopic).WithMany(p => p.InverseParentTopic)
                .HasForeignKey(d => d.ParentTopicId)
                .HasConstraintName("fk_grammar_topic_parent");
        });

        modelBuilder.Entity<GrammarTopicLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_grammar_topic_level");

            entity.ToTable("grammar_topic_level");

            entity.HasIndex(e => e.LanguageLevelId, "idx_grammar_topic_level_level");

            entity.HasIndex(e => new { e.GrammarTopicId, e.LanguageLevelId }, "uq_grammar_topic_level").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.GrammarTopicId).HasColumnName("grammar_topic_id");
            entity.Property(e => e.LanguageLevelId).HasColumnName("language_level_id");
            entity.Property(e => e.LearningStatus).HasColumnName("learning_status");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)1)
                .HasColumnName("priority");
            entity.Property(e => e.TargetMastery)
                .HasPrecision(5, 4)
                .HasColumnName("target_mastery");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.GrammarTopic).WithMany(p => p.GrammarTopicLevels)
                .HasForeignKey(d => d.GrammarTopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_grammar_topic_level_topic");

            entity.HasOne(d => d.LanguageLevel).WithMany(p => p.GrammarTopicLevels)
                .HasForeignKey(d => d.LanguageLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_grammar_topic_level_level");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_language");

            entity.ToTable("language");

            entity.HasIndex(e => e.Code, "uq_language_code").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
        });

        modelBuilder.Entity<LanguageLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_language_level");

            entity.ToTable("language_level");

            entity.HasIndex(e => e.LanguageId, "idx_language_level_language");

            entity.HasIndex(e => new { e.LanguageId, e.Code }, "uq_language_level_code").IsUnique();

            entity.HasIndex(e => new { e.LanguageId, e.Sequence }, "uq_language_level_sequence").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.CefrLevel).HasColumnName("cefr_level");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Sequence).HasColumnName("sequence");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Language).WithMany(p => p.LanguageLevels)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_language_level_language");
        });

        modelBuilder.Entity<Learner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_learner");

            entity.ToTable("learner");

            entity.HasIndex(e => e.IdentityUserId, "uq_learner_identity_user").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(150)
                .HasColumnName("display_name");
            entity.Property(e => e.IdentityUserId).HasColumnName("identity_user_id");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
        });

        modelBuilder.Entity<LearnerLanguage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_learner_language");

            entity.ToTable("learner_language");

            entity.HasIndex(e => new { e.LearnerId, e.LanguageId }, "uq_learner_language").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.IsPrimary).HasColumnName("is_primary");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.LearnerId).HasColumnName("learner_id");
            entity.Property(e => e.TargetLevelId).HasColumnName("target_level_id");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");

            entity.HasOne(d => d.Language).WithMany(p => p.LearnerLanguages)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_learner_language_language");

            entity.HasOne(d => d.Learner).WithMany(p => p.LearnerLanguages)
                .HasForeignKey(d => d.LearnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_learner_language_learner");

            entity.HasOne(d => d.TargetLevel).WithMany(p => p.LearnerLanguages)
                .HasForeignKey(d => d.TargetLevelId)
                .HasConstraintName("fk_learner_language_target_level");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_question");

            entity.ToTable("question");

            entity.HasIndex(e => e.LanguageId, "idx_question_language");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.Configuration)
                .HasColumnType("jsonb")
                .HasColumnName("configuration");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Difficulty).HasColumnName("difficulty");
            entity.Property(e => e.Explanation).HasColumnName("explanation");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Prompt).HasColumnName("prompt");
            entity.Property(e => e.QuestionType).HasColumnName("question_type");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Language).WithMany(p => p.Questions)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_language");
        });

        modelBuilder.Entity<QuestionAttempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_question_attempt");

            entity.ToTable("question_attempt");

            entity.HasIndex(e => e.LearnerId, "idx_question_attempt_learner");

            entity.HasIndex(e => new { e.LearnerId, e.AnsweredAtUtc }, "idx_question_attempt_learner_answered").IsDescending(false, true);

            entity.HasIndex(e => e.QuestionId, "idx_question_attempt_question");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AnsweredAtUtc).HasColumnName("answered_at_utc");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.IsCorrect).HasColumnName("is_correct");
            entity.Property(e => e.LearnerId).HasColumnName("learner_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.Response)
                .HasColumnType("jsonb")
                .HasColumnName("response");
            entity.Property(e => e.Score)
                .HasPrecision(5, 4)
                .HasColumnName("score");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");

            entity.HasOne(d => d.Learner).WithMany(p => p.QuestionAttempts)
                .HasForeignKey(d => d.LearnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_attempt_learner");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionAttempts)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_attempt_question");
        });

        modelBuilder.Entity<QuestionGrammarTopic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_question_grammar_topic");

            entity.ToTable("question_grammar_topic");

            entity.HasIndex(e => new { e.QuestionId, e.GrammarTopicId }, "uq_question_grammar_topic").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.GrammarTopicId).HasColumnName("grammar_topic_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.Weight)
                .HasPrecision(5, 4)
                .HasDefaultValue(1m)
                .HasColumnName("weight");

            entity.HasOne(d => d.GrammarTopic).WithMany(p => p.QuestionGrammarTopics)
                .HasForeignKey(d => d.GrammarTopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_grammar_topic_topic");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionGrammarTopics)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_grammar_topic_question");
        });

        modelBuilder.Entity<QuestionLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_question_level");

            entity.ToTable("question_level");

            entity.HasIndex(e => e.LanguageLevelId, "idx_question_level_level");

            entity.HasIndex(e => new { e.QuestionId, e.LanguageLevelId }, "uq_question_level").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.LanguageLevelId).HasColumnName("language_level_id");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");

            entity.HasOne(d => d.LanguageLevel).WithMany(p => p.QuestionLevels)
                .HasForeignKey(d => d.LanguageLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_level_level");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionLevels)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_level_question");
        });

        modelBuilder.Entity<QuestionVocabularyItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_question_vocabulary_item");

            entity.ToTable("question_vocabulary_item");

            entity.HasIndex(e => new { e.QuestionId, e.VocabularyItemId }, "uq_question_vocabulary_item").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.VocabularyItemId).HasColumnName("vocabulary_item_id");
            entity.Property(e => e.Weight)
                .HasPrecision(5, 4)
                .HasDefaultValue(1m)
                .HasColumnName("weight");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionVocabularyItems)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_vocabulary_item_question");

            entity.HasOne(d => d.VocabularyItem).WithMany(p => p.QuestionVocabularyItems)
                .HasForeignKey(d => d.VocabularyItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_question_vocabulary_item_item");
        });

        modelBuilder.Entity<VocabularyItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_vocabulary_item");

            entity.ToTable("vocabulary_item");

            entity.HasIndex(e => e.LanguageId, "idx_vocabulary_item_language");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Lemma)
                .HasMaxLength(250)
                .HasColumnName("lemma");
            entity.Property(e => e.LexicalData)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("lexical_data");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PartOfSpeech).HasColumnName("part_of_speech");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.Translation)
                .HasMaxLength(500)
                .HasColumnName("translation");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Language).WithMany(p => p.VocabularyItems)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_item_language");
        });

        modelBuilder.Entity<VocabularyItemLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_vocabulary_item_level");

            entity.ToTable("vocabulary_item_level");

            entity.HasIndex(e => e.LanguageLevelId, "idx_vocabulary_item_level_level");

            entity.HasIndex(e => new { e.VocabularyItemId, e.LanguageLevelId }, "uq_vocabulary_item_level").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.LanguageLevelId).HasColumnName("language_level_id");
            entity.Property(e => e.LearningStatus).HasColumnName("learning_status");
            entity.Property(e => e.Priority)
                .HasDefaultValue((short)1)
                .HasColumnName("priority");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");
            entity.Property(e => e.VocabularyItemId).HasColumnName("vocabulary_item_id");

            entity.HasOne(d => d.LanguageLevel).WithMany(p => p.VocabularyItemLevels)
                .HasForeignKey(d => d.LanguageLevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_item_level_level");

            entity.HasOne(d => d.VocabularyItem).WithMany(p => p.VocabularyItemLevels)
                .HasForeignKey(d => d.VocabularyItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_item_level_item");
        });

        modelBuilder.Entity<VocabularyItemTopic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_vocabulary_item_topic");

            entity.ToTable("vocabulary_item_topic");

            entity.HasIndex(e => new { e.VocabularyItemId, e.VocabularyTopicId }, "uq_vocabulary_item_topic").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.VocabularyItemId).HasColumnName("vocabulary_item_id");
            entity.Property(e => e.VocabularyTopicId).HasColumnName("vocabulary_topic_id");

            entity.HasOne(d => d.VocabularyItem).WithMany(p => p.VocabularyItemTopics)
                .HasForeignKey(d => d.VocabularyItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_item_topic_item");

            entity.HasOne(d => d.VocabularyTopic).WithMany(p => p.VocabularyItemTopics)
                .HasForeignKey(d => d.VocabularyTopicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_item_topic_topic");
        });

        modelBuilder.Entity<VocabularyTopic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_vocabulary_topic");

            entity.ToTable("vocabulary_topic");

            entity.HasIndex(e => e.LanguageId, "idx_vocabulary_topic_language");

            entity.HasIndex(e => new { e.LanguageId, e.Code }, "uq_vocabulary_topic_code").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ArchivedAtUtc).HasColumnName("archived_at_utc");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsPublished)
                .HasDefaultValue(true)
                .HasColumnName("is_published");
            entity.Property(e => e.LanguageId).HasColumnName("language_id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.SortOrder).HasColumnName("sort_order");
            entity.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.Property(e => e.UpdatedByUserId).HasColumnName("updated_by_user_id");

            entity.HasOne(d => d.Language).WithMany(p => p.VocabularyTopics)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_vocabulary_topic_language");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
