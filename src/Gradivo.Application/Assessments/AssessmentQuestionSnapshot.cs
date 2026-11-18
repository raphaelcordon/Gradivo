using System.Text.Json;
using Gradivo.Domain.Enums;
using Gradivo.Domain.Questions;

namespace Gradivo.Application.Assessments;

public sealed record AssessmentQuestionSnapshot(int SchemaVersion, QuestionType QuestionType, string Prompt, QuestionConfiguration Configuration, string? Explanation, Guid SourceQuestionId, IReadOnlyList<AssessmentSnapshotGrammarTopic> GrammarTopics, IReadOnlyList<AssessmentSnapshotVocabularyItem>? VocabularyItems = null);
public sealed record AssessmentSnapshotGrammarTopic(Guid Id, string Code, string Name, decimal Weight);
public sealed record AssessmentSnapshotVocabularyItem(Guid Id, string Lemma, string Translation, decimal Weight);

public static class AssessmentQuestionSnapshotSerializer
{
    public const int CurrentSchemaVersion = 1;
    public static string Serialize(AssessmentQuestionSnapshot snapshot) => JsonSerializer.Serialize(snapshot, JsonSerializerOptions.Web);
    public static AssessmentQuestionSnapshot Deserialize(string json)
    {
        var snapshot = JsonSerializer.Deserialize<AssessmentQuestionSnapshot>(json, JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException("Assessment question snapshot JSON cannot be null.");
        if (snapshot.SchemaVersion != CurrentSchemaVersion) throw new InvalidOperationException("The assessment question snapshot version is unsupported.");
        return snapshot;
    }
}
