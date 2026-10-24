using Gradivo.Domain.Enums;

namespace Gradivo.Application.Curriculum;

/// <summary>
/// Provides read-only access to the published curriculum catalogue.
/// </summary>
public interface ICurriculumQueryService
{
    Task<IReadOnlyList<LanguageDto>> GetLanguagesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LanguageLevelDto>> GetLanguageLevelsAsync(
        Guid languageId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GrammarTopicDto>> GetGrammarTopicsAsync(
        Guid languageId,
        Guid languageLevelId,
        CancellationToken cancellationToken = default);
}

public sealed record LanguageDto(Guid Id, string Code, string Name);

public sealed record LanguageLevelDto(
    Guid Id,
    string Code,
    string DisplayName,
    CefrLevel CefrLevel,
    int Sequence);

public sealed record GrammarTopicDto(
    Guid Id,
    Guid? ParentTopicId,
    string Code,
    string Name,
    string? Description,
    int SortOrder,
    LearningStatus LearningStatus,
    decimal? TargetMastery,
    short Priority);
