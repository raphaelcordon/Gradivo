using Gradivo.Domain.Enums;

namespace Gradivo.Application.LearningPath;

/// <summary>
/// Projects published curriculum, product availability and optional learner
/// evidence into the read model consumed by the Learning Path experience.
/// </summary>
public interface ILearningPathQueryService
{
    Task<LearningPathDto?> GetAsync(
        string languageCode,
        Guid? learnerId,
        CancellationToken cancellationToken = default);
}

public sealed record LearningPathDto(
    Guid LanguageId,
    string LanguageCode,
    string LanguageName,
    Guid? CurrentStageId,
    IReadOnlyList<CefrLevelPathDto> Levels);

public sealed record CefrLevelPathDto(
    CefrLevel Level,
    string Code,
    string DisplayName,
    LearningPathAvailability Availability,
    bool IsCurrent,
    IReadOnlyList<LearningStagePathDto> Stages);

public sealed record LearningStagePathDto(
    Guid? Id,
    string Code,
    string DisplayName,
    LearningPathAvailability Availability,
    bool IsCurrent,
    IReadOnlyList<LearningPathCompetencyDto> Competencies,
    IReadOnlyList<LearningPathVocabularyTopicDto> VocabularyTopics);

public sealed record LearningPathCompetencyDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    LearningStatus CurriculumStatus,
    LearningPathEvidenceState? EvidenceState);

public sealed record LearningPathVocabularyTopicDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    int ItemCount,
    int NotYetKnownCount,
    int LearningCount,
    int ConfidentCount,
    LearningPathVocabularyFamiliarityState? FamiliarityState);

public enum LearningPathAvailability
{
    Available = 1,
    Planned = 2,
    ComingLater = 3
}

public enum LearningPathEvidenceState
{
    NotAssessed = 1,
    Developing = 2,
    Demonstrated = 3
}

/// <summary>
/// A learner-recorded vocabulary familiarity roll-up. This is deliberately
/// distinct from assessment-derived competency evidence.
/// </summary>
public enum LearningPathVocabularyFamiliarityState
{
    NotYetKnown = 1,
    Learning = 2,
    Confident = 3
}
