using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bouchonnois.Api;

/// <summary>Postgres ne sait pas stocker le caractère nul : on le refuse à l'entrée de l'API</summary>
public class TexteSansCaractèreNul : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var texte = reader.GetString();

        return texte?.Contains('\0') == true
            ? throw new JsonException("Le caractère nul est interdit")
            : texte;
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        => writer.WriteStringValue(value);
}
