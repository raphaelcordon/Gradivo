using Gradivo.Application.Assessments;
using Gradivo.Application.LearningPath;
using Gradivo.Data;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.LearningPath;

internal sealed class LearningPathQueryService(GradivoDbContext dbContext) : ILearningPathQueryService
{
    private const int MinimumAnswersForDemonstrated = 4;
    private const decimal DemonstratedCorrectThreshold = 0.75m;
    private const decimal ConfidentVocabularyTopicThreshold = 0.75m;

    public async Task<LearningPathDto?> GetAsync(
        string languageCode,
        Guid? learnerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);

        var language = await dbContext.Languages
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Code == languageCode
                    && item.IsPublished
                    && item.ArchivedAtUtc == null,
                cancellationToken);

        if (language is null)
        {
            return null;
        }

        var stages = await dbContext.LanguageLevels
            .AsNoTracking()
            .Where(level =>
                level.LanguageId == language.Id
                && level.IsPublished
                && level.ArchivedAtUtc == null)
            .OrderBy(level => level.Sequence)
            .ThenBy(level => level.Code)
            .Select(level => new StageProjection(
                level.Id,
                level.Code,
                level.DisplayName,
                level.CefrLevel,
                level.Sequence,
                level.GrammarTopicLevels
                    .Where(assignment =>
                        assignment.ArchivedAtUtc == null
                        && assignment.GrammarTopic.IsPublished
                        && assignment.GrammarTopic.ArchivedAtUtc == null)
                    .OrderBy(assignment => assignment.GrammarTopic.SortOrder)
                    .ThenBy(assignment => assignment.Priority)
                    .Select(assignment => new CompetencyProjection(
                        assignment.GrammarTopic.Id,
                        assignment.GrammarTopic.Code,
                        assignment.GrammarTopic.Name,
                        assignment.GrammarTopic.Description,
                        assignment.LearningStatus))
                    .ToList()))
            .ToListAsync(cancellationToken);

        var stageIds = stages.Select(stage => stage.Id).ToList();
        var vocabularyAssignments = await dbContext.VocabularyItemLevels
            .AsNoTracking()
            .Where(assignment =>
                stageIds.Contains(assignment.LanguageLevelId)
                && assignment.ArchivedAtUtc == null
                && assignment.VocabularyItem.IsPublished
                && assignment.VocabularyItem.ArchivedAtUtc == null)
            .SelectMany(assignment => assignment.VocabularyItem.VocabularyItemTopics
                .Where(link =>
                    link.VocabularyTopic.IsPublished
                    && link.VocabularyTopic.ArchivedAtUtc == null)
                .Select(link => new VocabularyAssignmentProjection(
                    assignment.LanguageLevelId,
                    assignment.VocabularyItemId,
                    link.VocabularyTopic.Id,
                    link.VocabularyTopic.Code,
                    link.VocabularyTopic.Name,
                    link.VocabularyTopic.Description,
                    link.VocabularyTopic.SortOrder)))
            .ToListAsync(cancellationToken);

        var vocabularyItemIds = vocabularyAssignments
            .Select(assignment => assignment.VocabularyItemId)
            .Distinct()
            .ToList();
        var vocabularyStatuses = learnerId is null
            ? new Dictionary<Guid, LearnerVocabularyStatus>()
            : await dbContext.LearnerVocabularyItems
                .AsNoTracking()
                .Where(item => item.LearnerId == learnerId.Value && vocabularyItemIds.Contains(item.VocabularyItemId))
                .ToDictionaryAsync(item => item.VocabularyItemId, item => item.SelfAssessmentStatus, cancellationToken);

        var vocabularyTopicsByStage = vocabularyAssignments
            .GroupBy(assignment => new VocabularyTopicGroupKey(
                assignment.LanguageLevelId,
                assignment.VocabularyTopicId,
                assignment.Code,
                assignment.Name,
                assignment.Description,
                assignment.SortOrder))
            .GroupBy(group => group.Key.LanguageLevelId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<LearningPathVocabularyTopicDto>)group
                    .OrderBy(topic => topic.Key.SortOrder)
                    .ThenBy(topic => topic.Key.Name)
                    .Select(topic => ToVocabularyTopicDto(topic, vocabularyStatuses, learnerId is not null))
                    .ToList());

        stages = stages
            .Select(stage => stage with
            {
                VocabularyTopics = vocabularyTopicsByStage.GetValueOrDefault(stage.Id, [])
            })
            .ToList();

        var currentStageId = learnerId is null
            ? null
            : await GetCurrentStageIdAsync(learnerId.Value, language.Id, stages, cancellationToken);
        var evidence = learnerId is null
            ? []
            : await GetEvidenceAsync(learnerId.Value, language.Id, cancellationToken);

        var levels = Enum.GetValues<CefrLevel>()
            .Select(level => ToLevelDto(level, stages, currentStageId, evidence, learnerId is not null))
            .ToList();

        return new LearningPathDto(
            language.Id,
            language.Code,
            language.Name,
            currentStageId,
            levels);
    }

    private async Task<Guid?> GetCurrentStageIdAsync(
        Guid learnerId,
        Guid languageId,
        IReadOnlyList<StageProjection> stages,
        CancellationToken cancellationToken)
    {
        var activityStageId = await dbContext.AssessmentSessions
            .AsNoTracking()
            .Where(session =>
                session.LearnerId == learnerId
                && session.LanguageLevel.LanguageId == languageId
                && (session.Status == AssessmentSessionStatus.InProgress
                    || session.Status == AssessmentSessionStatus.Completed))
            .OrderByDescending(session => session.Status == AssessmentSessionStatus.InProgress)
            .ThenByDescending(session => session.CompletedAtUtc ?? session.StartedAtUtc)
            .Select(session => (Guid?)session.LanguageLevelId)
            .FirstOrDefaultAsync(cancellationToken);

        if (activityStageId is not null)
        {
            return activityStageId;
        }

        var targetStageId = await dbContext.LearnerLanguages
            .AsNoTracking()
            .Where(item => item.LearnerId == learnerId && item.LanguageId == languageId)
            .OrderByDescending(item => item.IsPrimary)
            .Select(item => item.TargetLevelId)
            .FirstOrDefaultAsync(cancellationToken);

        return targetStageId ?? stages.FirstOrDefault()?.Id;
    }

    private async Task<Dictionary<Guid, EvidenceTotals>> GetEvidenceAsync(
        Guid learnerId,
        Guid languageId,
        CancellationToken cancellationToken)
    {
        var attempts = await dbContext.QuestionAttempts
            .AsNoTracking()
            .Where(attempt =>
                attempt.AssessmentSessionQuestion.AssessmentSession.LearnerId == learnerId
                && attempt.AssessmentSessionQuestion.AssessmentSession.LanguageLevel.LanguageId == languageId)
            .Select(attempt => new AttemptProjection(
                attempt.IsCorrect,
                attempt.AssessmentSessionQuestion.Snapshot))
            .ToListAsync(cancellationToken);

        var totals = new Dictionary<Guid, EvidenceTotals>();

        foreach (var attempt in attempts)
        {
            var snapshot = AssessmentQuestionSnapshotSerializer.Deserialize(attempt.Snapshot);

            foreach (var topic in snapshot.GrammarTopics)
            {
                totals.TryGetValue(topic.Id, out var total);
                totals[topic.Id] = new EvidenceTotals(
                    total.Answered + 1,
                    total.Correct + (attempt.IsCorrect ? 1 : 0));
            }
        }

        return totals;
    }

    private static CefrLevelPathDto ToLevelDto(
        CefrLevel level,
        IReadOnlyList<StageProjection> stages,
        Guid? currentStageId,
        IReadOnlyDictionary<Guid, EvidenceTotals> evidence,
        bool includesLearnerEvidence)
    {
        var levelStages = stages
            .Where(stage => stage.CefrLevel == level)
            .Select(stage => new LearningStagePathDto(
                stage.Id,
                stage.Code,
                stage.DisplayName,
                LearningPathAvailability.Available,
                stage.Id == currentStageId,
                stage.Competencies
                    .Select(competency => new LearningPathCompetencyDto(
                        competency.Id,
                        competency.Code,
                        competency.Name,
                        competency.Description,
                        competency.CurriculumStatus,
                        includesLearnerEvidence
                            ? ToEvidenceState(evidence.GetValueOrDefault(competency.Id))
                            : null))
                    .ToList(),
                stage.VocabularyTopics))
            .ToList();

        if (level == CefrLevel.A1 && !levelStages.Any(stage => stage.Code == "A1.2"))
        {
            levelStages.Add(new LearningStagePathDto(
                null,
                "A1.2",
                "Planned content",
                LearningPathAvailability.Planned,
                false,
                [],
                []));
        }

        return new CefrLevelPathDto(
            level,
            level.ToString(),
            GetLevelDisplayName(level),
            levelStages.Count == 0 ? LearningPathAvailability.ComingLater : LearningPathAvailability.Available,
            levelStages.Any(stage => stage.IsCurrent),
            levelStages);
    }

    private static LearningPathEvidenceState ToEvidenceState(EvidenceTotals totals)
    {
        if (totals.Answered == 0)
        {
            return LearningPathEvidenceState.NotAssessed;
        }

        return totals.Answered >= MinimumAnswersForDemonstrated
                && (decimal)totals.Correct / totals.Answered >= DemonstratedCorrectThreshold
            ? LearningPathEvidenceState.Demonstrated
            : LearningPathEvidenceState.Developing;
    }

    private static LearningPathVocabularyTopicDto ToVocabularyTopicDto(
        IGrouping<VocabularyTopicGroupKey, VocabularyAssignmentProjection> topic,
        IReadOnlyDictionary<Guid, LearnerVocabularyStatus> statuses,
        bool includesLearnerEvidence)
    {
        var itemIds = topic.Select(item => item.VocabularyItemId).Distinct().ToList();
        if (!includesLearnerEvidence)
        {
            return new LearningPathVocabularyTopicDto(
                topic.Key.VocabularyTopicId,
                topic.Key.Code,
                topic.Key.Name,
                topic.Key.Description,
                itemIds.Count,
                0,
                0,
                0,
                null);
        }

        var notYetKnownCount = itemIds.Count(itemId =>
            !statuses.TryGetValue(itemId, out var status) || status == LearnerVocabularyStatus.NotYetKnown);
        var learningCount = itemIds.Count(itemId =>
            statuses.GetValueOrDefault(itemId) == LearnerVocabularyStatus.Learning);
        var confidentCount = itemIds.Count(itemId =>
            statuses.GetValueOrDefault(itemId) == LearnerVocabularyStatus.Confident);
        var familiarityState = confidentCount >= itemIds.Count * ConfidentVocabularyTopicThreshold
            ? LearningPathVocabularyFamiliarityState.Confident
            : learningCount > 0 || confidentCount > 0
                ? LearningPathVocabularyFamiliarityState.Learning
                : LearningPathVocabularyFamiliarityState.NotYetKnown;

        return new LearningPathVocabularyTopicDto(
            topic.Key.VocabularyTopicId,
            topic.Key.Code,
            topic.Key.Name,
            topic.Key.Description,
            itemIds.Count,
            notYetKnownCount,
            learningCount,
            confidentCount,
            familiarityState);
    }

    private static string GetLevelDisplayName(CefrLevel level) => level switch
    {
        CefrLevel.A1 => "Beginner",
        CefrLevel.A2 => "Elementary",
        CefrLevel.B1 => "Intermediate",
        CefrLevel.B2 => "Upper intermediate",
        CefrLevel.C1 => "Advanced",
        CefrLevel.C2 => "Proficient",
        _ => level.ToString()
    };

    private sealed record StageProjection(
        Guid Id,
        string Code,
        string DisplayName,
        CefrLevel CefrLevel,
        int Sequence,
        IReadOnlyList<CompetencyProjection> Competencies)
    {
        public IReadOnlyList<LearningPathVocabularyTopicDto> VocabularyTopics { get; init; } = [];
    }

    private sealed record CompetencyProjection(
        Guid Id,
        string Code,
        string Name,
        string? Description,
        LearningStatus CurriculumStatus);

    private sealed record AttemptProjection(bool IsCorrect, string Snapshot);
    private sealed record VocabularyAssignmentProjection(
        Guid LanguageLevelId,
        Guid VocabularyItemId,
        Guid VocabularyTopicId,
        string Code,
        string Name,
        string? Description,
        int SortOrder);
    private sealed record VocabularyTopicGroupKey(
        Guid LanguageLevelId,
        Guid VocabularyTopicId,
        string Code,
        string Name,
        string? Description,
        int SortOrder);
    private readonly record struct EvidenceTotals(int Answered, int Correct);
}
