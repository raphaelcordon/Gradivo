using System.Text.Json;

namespace Gradivo.Data.Generated.Entities;

public partial class VocabularyItem
{
    public JsonElement GetLexicalData()
    {
        using var document = JsonDocument.Parse(LexicalData);
        return document.RootElement.Clone();
    }

    public void SetLexicalData(JsonElement lexicalData)
    {
        LexicalData = lexicalData.GetRawText();
    }
}
