using Gradivo.Domain.Enums;

namespace Gradivo.Application.Vocabulary;

public interface ILearnerVocabularyInventoryService
{
    Task<IReadOnlyList<LearnerVocabularyStateDto>> GetStatesAsync(
        IReadOnlyCollection<Guid> vocabularyItemIds,
        CancellationToken cancellationToken = default);

    Task<LearnerVocabularyStateDto> SetStateAsync(
        Guid vocabularyItemId,
        LearnerVocabularyStatus status,
        CancellationToken cancellationToken = default);

    Task<LearnerVocabularyStateDto> SetPracticePriorityAsync(
        Guid vocabularyItemId,
        bool isPracticePriority,
        CancellationToken cancellationToken = default);
}

public sealed record LearnerVocabularyStateDto(
    Guid VocabularyItemId,
    LearnerVocabularyStatus Status,
    DateTimeOffset SelfAssessedAtUtc,
    bool IsPracticePriority = false);
