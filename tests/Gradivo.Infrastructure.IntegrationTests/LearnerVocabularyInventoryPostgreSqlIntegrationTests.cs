using Gradivo.Application.Identity;
using Gradivo.Application.Vocabulary;
using Gradivo.Data;
using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Gradivo.Infrastructure.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

[Collection(PostgreSqlCollection.Name)]
public sealed class LearnerVocabularyInventoryPostgreSqlIntegrationTests(PostgreSqlFixture databaseFixture)
{
    [Fact]
    public async Task SetStateAsync_creates_then_updates_the_authenticated_learners_state()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var vocabularyItemId = await CreateVocabularyItemAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<ILearnerVocabularyInventoryService>();

        var created = await service.SetStateAsync(
            vocabularyItemId,
            LearnerVocabularyStatus.Learning,
            TestContext.Current.CancellationToken);
        var updated = await service.SetStateAsync(
            vocabularyItemId,
            LearnerVocabularyStatus.Confident,
            TestContext.Current.CancellationToken);
        var states = await service.GetStatesAsync(
            [vocabularyItemId, vocabularyItemId],
            TestContext.Current.CancellationToken);

        Assert.Equal(vocabularyItemId, created.VocabularyItemId);
        Assert.Equal(LearnerVocabularyStatus.Learning, created.Status);
        Assert.Equal(LearnerVocabularyStatus.Confident, updated.Status);
        Assert.True(updated.SelfAssessedAtUtc >= created.SelfAssessedAtUtc);
        var returned = Assert.Single(states);
        Assert.Equal(LearnerVocabularyStatus.Confident, returned.Status);

        await using var context = CreateDbContext(connectionString);
        var storedItems = await context.LearnerVocabularyItems
            .Where(item => item.LearnerId == learnerId && item.VocabularyItemId == vocabularyItemId)
            .ToListAsync(TestContext.Current.CancellationToken);

        var stored = Assert.Single(storedItems);
        Assert.Equal(LearnerVocabularyStatus.Confident, stored.SelfAssessmentStatus);
    }

    [Fact]
    public async Task States_are_scoped_to_the_authenticated_learner()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var firstLearnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var secondLearnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        var vocabularyItemId = await CreateVocabularyItemAsync(connectionString, TestContext.Current.CancellationToken);
        await using var firstProvider = CreateServiceProvider(connectionString, firstLearnerId);
        await using var secondProvider = CreateServiceProvider(connectionString, secondLearnerId);
        var firstService = firstProvider.GetRequiredService<ILearnerVocabularyInventoryService>();
        var secondService = secondProvider.GetRequiredService<ILearnerVocabularyInventoryService>();

        await firstService.SetStateAsync(
            vocabularyItemId,
            LearnerVocabularyStatus.NotYetKnown,
            TestContext.Current.CancellationToken);

        var secondLearnerStates = await secondService.GetStatesAsync(
            [vocabularyItemId],
            TestContext.Current.CancellationToken);

        Assert.Empty(secondLearnerStates);
    }

    [Fact]
    public async Task SetStateAsync_rejects_an_unavailable_vocabulary_item()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var service = provider.GetRequiredService<ILearnerVocabularyInventoryService>();

        await Assert.ThrowsAsync<LearnerVocabularyItemNotFoundException>(() =>
            service.SetStateAsync(
                Guid.CreateVersion7(),
                LearnerVocabularyStatus.Learning,
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Catalogue_returns_the_a11_vocabulary_with_the_authenticated_learners_state()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        var learnerId = await CreateLearnerAsync(connectionString, TestContext.Current.CancellationToken);
        await using var provider = CreateServiceProvider(connectionString, learnerId);
        var inventoryService = provider.GetRequiredService<ILearnerVocabularyInventoryService>();
        var catalogueService = provider.GetRequiredService<IVocabularyCatalogueService>();
        var languageLevelId = await GetGermanA11LanguageLevelIdAsync(
            connectionString,
            TestContext.Current.CancellationToken);
        var gehenId = Guid.Parse("019a6d00-0001-7000-8000-000000000409");

        await inventoryService.SetStateAsync(
            gehenId,
            LearnerVocabularyStatus.Confident,
            TestContext.Current.CancellationToken);
        var catalogue = await catalogueService.GetForLevelAsync(
            languageLevelId,
            TestContext.Current.CancellationToken);

        Assert.NotNull(catalogue);
        Assert.Equal("de", catalogue.LanguageCode);
        Assert.Equal("A1.1", catalogue.LevelCode);
        Assert.Equal(90, catalogue.Items.Count);
        var gehen = Assert.Single(catalogue.Items, item => item.Id == gehenId);
        Assert.Equal("gehen", gehen.Lemma);
        Assert.Equal(LearnerVocabularyStatus.Confident, gehen.PersonalStatus);
        Assert.NotEmpty(gehen.Topics);
    }

    [Fact]
    public async Task Public_catalogue_returns_vocabulary_without_learner_state()
    {
        var connectionString = await databaseFixture.CreateDatabaseAsync();
        await using var provider = CreateServiceProvider(connectionString, Guid.CreateVersion7());
        var catalogueService = provider.GetRequiredService<IVocabularyCatalogueService>();
        var languageLevelId = await GetGermanA11LanguageLevelIdAsync(
            connectionString,
            TestContext.Current.CancellationToken);

        var catalogue = await catalogueService.GetPublicForLevelAsync(
            languageLevelId,
            TestContext.Current.CancellationToken);

        Assert.NotNull(catalogue);
        Assert.Equal(90, catalogue.Items.Count);
        Assert.All(catalogue.Items, item =>
        {
            Assert.Null(item.PersonalStatus);
            Assert.Null(item.SelfAssessedAtUtc);
            Assert.False(item.IsPracticePriority);
        });
    }

    private static ServiceProvider CreateServiceProvider(string connectionString, Guid learnerId)
    {
        var configuration = new ConfigurationManager
        {
            ["ConnectionStrings:GradivoDatabase"] = connectionString
        };
        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);
        services.AddScoped<IAuthenticatedLearnerService>(_ => new TestAuthenticatedLearnerService(learnerId));

        return services.BuildServiceProvider();
    }

    private static async Task<Guid> CreateLearnerAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);
        var learner = new Learner
        {
            Id = Guid.CreateVersion7(),
            DisplayName = "Vocabulary inventory learner",
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        context.Learners.Add(learner);
        await context.SaveChangesAsync(cancellationToken);

        return learner.Id;
    }

    private static async Task<Guid> CreateVocabularyItemAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);
        var languageId = await context.Languages
            .Where(language => language.Code == "de")
            .Select(language => language.Id)
            .SingleAsync(cancellationToken);
        var vocabularyItem = new VocabularyItem
        {
            Id = Guid.CreateVersion7(),
            LanguageId = languageId,
            Lemma = "gehen",
            PartOfSpeech = PartOfSpeech.Verb,
            Translation = "to go",
            CreatedAtUtc = DateTimeOffset.UtcNow,
            IsPublished = true
        };

        context.VocabularyItems.Add(vocabularyItem);
        await context.SaveChangesAsync(cancellationToken);

        return vocabularyItem.Id;
    }

    private static GradivoDbContext CreateDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<GradivoDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new GradivoDbContext(options);
    }

    private static async Task<Guid> GetGermanA11LanguageLevelIdAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var context = CreateDbContext(connectionString);

        return await context.LanguageLevels
            .Where(level => level.Language.Code == "de" && level.Code == "A1.1")
            .Select(level => level.Id)
            .SingleAsync(cancellationToken);
    }

    private sealed class TestAuthenticatedLearnerService(Guid learnerId) : IAuthenticatedLearnerService
    {
        private readonly AuthenticatedLearnerDto _learner =
            new(learnerId, "Vocabulary inventory learner");

        public Task<AuthenticatedLearnerDto?> GetExistingLearnerAsync(
            CancellationToken cancellationToken = default) => Task.FromResult<AuthenticatedLearnerDto?>(_learner);

        public Task<AuthenticatedLearnerDto> EnsureLearnerAsync(
            CancellationToken cancellationToken = default) => Task.FromResult(_learner);
    }
}
