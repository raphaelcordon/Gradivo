using Gradivo.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gradivo.Data.Configurations;

public sealed class QuestionGrammarTopicConfiguration : IEntityTypeConfiguration<QuestionGrammarTopic>
{
    public void Configure(EntityTypeBuilder<QuestionGrammarTopic> builder)
    {
        builder.ToTable("question_grammar_topic"); builder.HasKey(x => x.Id).HasName("pk_question_grammar_topic"); builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever(); builder.Property(x => x.QuestionId).HasColumnName("question_id"); builder.Property(x => x.GrammarTopicId).HasColumnName("grammar_topic_id"); builder.Property(x => x.Weight).HasColumnName("weight").HasPrecision(5, 4).HasDefaultValue(1m); builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc"); builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
        builder.HasOne(x => x.Question).WithMany(x => x.QuestionGrammarTopics).HasForeignKey(x => x.QuestionId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_grammar_topic_question"); builder.HasOne(x => x.GrammarTopic).WithMany(x => x.QuestionGrammarTopics).HasForeignKey(x => x.GrammarTopicId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_question_grammar_topic_topic"); builder.HasIndex(x => new { x.QuestionId, x.GrammarTopicId }).IsUnique().HasDatabaseName("uq_question_grammar_topic");
    }
}
