using Gradivo.Data.Configurations;
using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Data;

public sealed class GradivoDbContext(DbContextOptions<GradivoDbContext> options) : DbContext(options)
{
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<LanguageLevel> LanguageLevels => Set<LanguageLevel>();
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<LearnerLanguage> LearnerLanguages => Set<LearnerLanguage>();
    public DbSet<GrammarTopic> GrammarTopics => Set<GrammarTopic>();
    public DbSet<GrammarTopicLevel> GrammarTopicLevels => Set<GrammarTopicLevel>();
    public DbSet<VocabularyItem> VocabularyItems => Set<VocabularyItem>();
    public DbSet<VocabularyTopic> VocabularyTopics => Set<VocabularyTopic>();
    public DbSet<VocabularyItemTopic> VocabularyItemTopics => Set<VocabularyItemTopic>();
    public DbSet<VocabularyItemLevel> VocabularyItemLevels => Set<VocabularyItemLevel>();
    public DbSet<LearnerVocabularyItem> LearnerVocabularyItems => Set<LearnerVocabularyItem>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionLevel> QuestionLevels => Set<QuestionLevel>();
    public DbSet<QuestionGrammarTopic> QuestionGrammarTopics => Set<QuestionGrammarTopic>();
    public DbSet<QuestionVocabularyItem> QuestionVocabularyItems => Set<QuestionVocabularyItem>();
    public DbSet<AssessmentSession> AssessmentSessions => Set<AssessmentSession>();
    public DbSet<AssessmentSessionQuestion> AssessmentSessionQuestions => Set<AssessmentSessionQuestion>();
    public DbSet<QuestionAttempt> QuestionAttempts => Set<QuestionAttempt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GradivoDbContext).Assembly);
    }
}
