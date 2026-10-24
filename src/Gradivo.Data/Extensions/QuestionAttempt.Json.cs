using System.Text.Json;

namespace Gradivo.Data.Generated.Entities;

public partial class QuestionAttempt
{
    public JsonElement GetResponse()
    {
        using var document = JsonDocument.Parse(Response);
        return document.RootElement.Clone();
    }

    public void SetResponse(JsonElement response)
    {
        Response = response.GetRawText();
    }
}
