using Gradivo.Domain.Enums;

namespace Gradivo.Application.Vocabulary;

public interface IVocabularyCatalogueService
{
    Task<VocabularyCatalogueDto?> GetForLevelAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default);

    Task<VocabularyCatalogueDto?> GetPublicForLevelAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default);
}

public sealed record VocabularyCatalogueDto(
    Guid LanguageLevelId,
    string LanguageCode,
    string LevelCode,
    IReadOnlyList<VocabularyCatalogueItemDto> Items);

public sealed record VocabularyCatalogueItemDto(
    Guid Id,
    string Lemma,
    PartOfSpeech PartOfSpeech,
    string? Translation,
    IReadOnlyList<string> Topics,
    LearnerVocabularyStatus? PersonalStatus,
    DateTimeOffset? SelfAssessedAtUtc,
    bool IsPracticePriority = false);
