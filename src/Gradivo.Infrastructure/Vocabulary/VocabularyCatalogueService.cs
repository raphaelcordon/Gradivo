using Gradivo.Application.Identity;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Vocabulary;

internal sealed class VocabularyCatalogueService(
    GradivoDbContext dbContext,
    IAuthenticatedLearnerService authenticatedLearnerService) : IVocabularyCatalogueService
{
    public async Task<VocabularyCatalogueDto?> GetForLevelAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        return await GetForLevelAsync(languageLevelId, learner.LearnerId, cancellationToken);
    }

    public Task<VocabularyCatalogueDto?> GetPublicForLevelAsync(
        Guid languageLevelId,
        CancellationToken cancellationToken = default) =>
        GetForLevelAsync(languageLevelId, null, cancellationToken);

    private async Task<VocabularyCatalogueDto?> GetForLevelAsync(
        Guid languageLevelId,
        Guid? learnerId,
        CancellationToken cancellationToken)
    {
        var level = await dbContext.LanguageLevels
            .AsNoTracking()
            .Where(level =>
                level.Id == languageLevelId
                && level.IsPublished
                && level.ArchivedAtUtc == null
                && level.Language.IsPublished
                && level.Language.ArchivedAtUtc == null)
            .Select(level => new
            {
                level.Id,
                LanguageCode = level.Language.Code,
                LevelCode = level.Code
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (level is null)
        {
            return null;
        }

        var items = await dbContext.VocabularyItems
            .AsNoTracking()
            .Where(item =>
                item.IsPublished
                && item.ArchivedAtUtc == null
                && item.VocabularyItemLevels.Any(assignment =>
                    assignment.LanguageLevelId == level.Id
                    && assignment.ArchivedAtUtc == null))
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Lemma)
            .Select(item => new
            {
                item.Id,
                item.Lemma,
                item.PartOfSpeech,
                item.Translation,
                Topics = item.VocabularyItemTopics
                    .Where(assignment =>
                        assignment.VocabularyTopic.IsPublished
                        && assignment.VocabularyTopic.ArchivedAtUtc == null)
                    .OrderBy(assignment => assignment.VocabularyTopic.SortOrder)
                    .Select(assignment => assignment.VocabularyTopic.Name)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var itemIds = items.Select(item => item.Id).ToList();
        var personalStates = learnerId is null
            ? new Dictionary<Guid, LearnerVocabularyStateDto>()
            : await dbContext.LearnerVocabularyItems
                .AsNoTracking()
                .Where(state => state.LearnerId == learnerId && itemIds.Contains(state.VocabularyItemId))
                .Select(state => new LearnerVocabularyStateDto(
                    state.VocabularyItemId,
                    state.SelfAssessmentStatus,
                    state.SelfAssessedAtUtc,
                    state.IsPracticePriority))
                .ToDictionaryAsync(state => state.VocabularyItemId, cancellationToken);

        return new VocabularyCatalogueDto(
            level.Id,
            level.LanguageCode,
            level.LevelCode,
            items.Select(item =>
            {
                personalStates.TryGetValue(item.Id, out var personalState);

                return new VocabularyCatalogueItemDto(
                    item.Id,
                    item.Lemma,
                    item.PartOfSpeech,
                    item.Translation,
                    item.Topics,
                    personalState?.Status,
                    personalState?.SelfAssessedAtUtc,
                    personalState?.IsPracticePriority ?? false);
            })
                .ToList());
    }
}
