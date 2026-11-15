using Gradivo.Application.Assessments;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;
using Xunit;

namespace Gradivo.Application.UnitTests;

public sealed class AssessmentQuestionSnapshotSerializerTests
{
    [Fact]
    public void Version_one_snapshot_round_trips_question_configuration_and_grammar_topics()
    {
        var optionId = Guid.CreateVersion7();
        var snapshot = new AssessmentQuestionSnapshot(
            AssessmentQuestionSnapshotSerializer.CurrentSchemaVersion,
            QuestionType.MultipleChoice,
            "Prompt",
            new QuestionConfiguration
            {
                Options = [new QuestionOption { Id = optionId, Text = "Answer" }],
                CorrectOptionId = optionId,
                CaseSensitive = false
            },
            "Explanation",
            Guid.CreateVersion7(),
            [new AssessmentSnapshotGrammarTopic(Guid.CreateVersion7(), "topic", "Topic", 1m)]);

        var restored = AssessmentQuestionSnapshotSerializer.Deserialize(
            AssessmentQuestionSnapshotSerializer.Serialize(snapshot));

        Assert.Equal(QuestionType.MultipleChoice, restored.QuestionType);
        Assert.Equal(optionId, restored.Configuration.Options![0].Id);
        Assert.False(restored.Configuration.CaseSensitive);
        Assert.Single(restored.GrammarTopics);
    }

    [Fact]
    public void Unsupported_snapshot_version_is_rejected()
    {
        const string snapshot = """
            {"schemaVersion":2,"questionType":1,"prompt":"Prompt","configuration":{}}
            """;

        Assert.Throws<InvalidOperationException>(
            () => AssessmentQuestionSnapshotSerializer.Deserialize(snapshot));
    }
}
