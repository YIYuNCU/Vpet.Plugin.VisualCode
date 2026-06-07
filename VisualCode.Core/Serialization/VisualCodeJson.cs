using System.Text.Json;
using System.Text.Json.Serialization;

namespace VisualCode.Core.Serialization;

public static class VisualCodeJson
{
    public static JsonSerializerOptions Options { get; } =
        new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
}
