using Gradivo.Data;
using Gradivo.Data.Entities;
using Gradivo.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Gradivo.Infrastructure.IntegrationTests;

public sealed class ExplicitPersistenceModelTests
{
    [Fact]
    public void PublicSchemaModel_registers_all_seventeen_entities_and_critical_store_types()
    {
        var options = new DbContextOptionsBuilder<GradivoDbContext>()
            .UseNpgsql("Host=localhost;Database=gradivo_integration_tests")
            .Options;
        using var context = new GradivoDbContext(options);

        var entityTypes = context.Model.GetEntityTypes();
        Assert.Equal(17, entityTypes.Count());
        Assert.Contains(entityTypes, type => type.ClrType == typeof(AssessmentSession));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(AssessmentSessionQuestion));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(QuestionAttempt));

        var question = context.Model.FindEntityType(typeof(Question))!;
        Assert.Equal("jsonb", question.FindProperty(nameof(Question.Configuration))!.GetColumnType());
        Assert.Equal("smallint", question.FindProperty(nameof(Question.QuestionType))!.GetColumnType());

        var session = context.Model.FindEntityType(typeof(AssessmentSession))!;
        Assert.Equal(typeof(AssessmentSessionStatus), session.FindProperty(nameof(AssessmentSession.Status))!.ClrType);
        Assert.Equal("smallint", session.FindProperty(nameof(AssessmentSession.Status))!.GetColumnType());

        var attempt = context.Model.FindEntityType(typeof(QuestionAttempt))!;
        Assert.Equal("jsonb", attempt.FindProperty(nameof(QuestionAttempt.Response))!.GetColumnType());
        Assert.NotNull(attempt.FindProperty(nameof(QuestionAttempt.AssessmentSessionQuestionId)));
        Assert.Null(attempt.FindProperty("LearnerId"));
        Assert.Null(attempt.FindProperty("QuestionId"));
    }
}
