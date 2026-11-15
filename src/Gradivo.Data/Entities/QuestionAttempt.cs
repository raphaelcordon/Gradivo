using System.Text.Json;
using Gradivo.Domain.Entities;

namespace Gradivo.Data.Entities;

public sealed class QuestionAttempt : Base
{
    public Guid AssessmentSessionQuestionId { get; set; }
    public string Response { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public decimal Score { get; set; }
    public DateTimeOffset AnsweredAtUtc { get; set; }
    public AssessmentSessionQuestion AssessmentSessionQuestion { get; set; } = null!;

    public JsonElement GetResponse()
    {
        using var document = JsonDocument.Parse(Response);
        return document.RootElement.Clone();
    }

    public void SetResponse(JsonElement response) => Response = response.GetRawText();
}
