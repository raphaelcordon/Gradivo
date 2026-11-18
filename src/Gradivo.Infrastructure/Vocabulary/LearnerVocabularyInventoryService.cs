using Gradivo.Application.Identity;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gradivo.Infrastructure.Vocabulary;

internal sealed class LearnerVocabularyInventoryService(
    GradivoDbContext dbContext,
    IAuthenticatedLearnerService authenticatedLearnerService) : ILearnerVocabularyInventoryService
{
    public async Task<IReadOnlyList<LearnerVocabularyStateDto>> GetStatesAsync(
        IReadOnlyCollection<Guid> vocabularyItemIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(vocabularyItemIds);

        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var distinctIds = vocabularyItemIds.Distinct().ToList();

        if (distinctIds.Count == 0)
        {
            return [];
        }

        return await dbContext.LearnerVocabularyItems
            .AsNoTracking()
            .Where(item =>
                item.LearnerId == learner.LearnerId
                && distinctIds.Contains(item.VocabularyItemId))
            .OrderBy(item => item.VocabularyItemId)
            .Select(item => new LearnerVocabularyStateDto(
                item.VocabularyItemId,
                item.SelfAssessmentStatus,
                item.SelfAssessedAtUtc,
                item.IsPracticePriority))
            .ToListAsync(cancellationToken);
    }

    public async Task<LearnerVocabularyStateDto> SetStateAsync(
        Guid vocabularyItemId,
        LearnerVocabularyStatus status,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var vocabularyItemExists = await dbContext.VocabularyItems.AnyAsync(
            item =>
                item.Id == vocabularyItemId
                && item.IsPublished
                && item.ArchivedAtUtc == null,
            cancellationToken);

        if (!vocabularyItemExists)
        {
            throw new LearnerVocabularyItemNotFoundException();
        }

        var now = DateTimeOffset.UtcNow;
        var existing = await dbContext.LearnerVocabularyItems
            .AsNoTracking()
            .Where(item => item.LearnerId == learner.LearnerId && item.VocabularyItemId == vocabularyItemId)
            .Select(item => new { item.IsPracticePriority })
            .SingleOrDefaultAsync(cancellationToken);

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO learner_vocabulary_item (
                id,
                learner_id,
                vocabulary_item_id,
                self_assessment_status,
                self_assessed_at_utc,
                created_at_utc,
                updated_at_utc)
            VALUES (
                {Guid.CreateVersion7()},
                {learner.LearnerId},
                {vocabularyItemId},
                {(short)status},
                {now},
                {now},
                NULL)
            ON CONFLICT (learner_id, vocabulary_item_id)
            DO UPDATE SET
                self_assessment_status = EXCLUDED.self_assessment_status,
                self_assessed_at_utc = EXCLUDED.self_assessed_at_utc,
                updated_at_utc = EXCLUDED.self_assessed_at_utc;
            """,
            cancellationToken);

        return new LearnerVocabularyStateDto(
            vocabularyItemId,
            status,
            now,
            existing?.IsPracticePriority ?? false);
    }

    public async Task<LearnerVocabularyStateDto> SetPracticePriorityAsync(
        Guid vocabularyItemId,
        bool isPracticePriority,
        CancellationToken cancellationToken = default)
    {
        var learner = await authenticatedLearnerService.EnsureLearnerAsync(cancellationToken);
        var vocabularyItemExists = await dbContext.VocabularyItems.AnyAsync(
            item =>
                item.Id == vocabularyItemId
                && item.IsPublished
                && item.ArchivedAtUtc == null,
            cancellationToken);

        if (!vocabularyItemExists)
        {
            throw new LearnerVocabularyItemNotFoundException();
        }

        var existing = await dbContext.LearnerVocabularyItems
            .AsNoTracking()
            .Where(item => item.LearnerId == learner.LearnerId && item.VocabularyItemId == vocabularyItemId)
            .Select(item => new LearnerVocabularyStateDto(
                item.VocabularyItemId,
                item.SelfAssessmentStatus,
                item.SelfAssessedAtUtc,
                item.IsPracticePriority))
            .SingleOrDefaultAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO learner_vocabulary_item (
                id,
                learner_id,
                vocabulary_item_id,
                self_assessment_status,
                is_practice_priority,
                self_assessed_at_utc,
                created_at_utc,
                updated_at_utc)
            VALUES (
                {Guid.CreateVersion7()},
                {learner.LearnerId},
                {vocabularyItemId},
                {(short)LearnerVocabularyStatus.NotYetKnown},
                {isPracticePriority},
                {now},
                {now},
                NULL)
            ON CONFLICT (learner_id, vocabulary_item_id)
            DO UPDATE SET
                is_practice_priority = EXCLUDED.is_practice_priority,
                updated_at_utc = EXCLUDED.created_at_utc;
            """,
            cancellationToken);

        return new LearnerVocabularyStateDto(
            vocabularyItemId,
            existing?.Status ?? LearnerVocabularyStatus.NotYetKnown,
            existing?.SelfAssessedAtUtc ?? now,
            isPracticePriority);
    }
}

public sealed class LearnerVocabularyItemNotFoundException : Exception
{
}
