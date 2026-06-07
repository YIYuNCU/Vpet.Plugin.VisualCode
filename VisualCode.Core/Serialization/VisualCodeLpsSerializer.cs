using System.Text;
using System.Text.Json;
using VisualCode.Core.Localization;
using VisualCode.Core.Model;

namespace VisualCode.Core.Serialization;

public static class VisualCodeLpsSerializer
{
    public static string Serialize(VisualCodeScriptDocument document)
    {
        var json = JsonSerializer.Serialize(document, VisualCodeJson.Options);
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
        var builder = new StringBuilder();
        builder.AppendLine("visualcode#script");
        builder.AppendLine($"version#{document.Version}");
        builder.AppendLine($"name#{Escape(document.Name)}");
        builder.AppendLine($"enabled#{document.Enabled.ToString().ToLowerInvariant()}");
        builder.AppendLine($"event#{document.Event.Type}");
        builder.AppendLine($"data#{base64}");
        return builder.ToString();
    }

    public static VisualCodeScriptDocument Deserialize(string text)
    {
        var data = ReadField(text, "data");
        if (string.IsNullOrWhiteSpace(data))
            throw new InvalidDataException(VisualCodeLocalizer.T("Serialization.MissingDataField"));

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(data));
            var document = JsonSerializer.Deserialize<VisualCodeScriptDocument>(json, VisualCodeJson.Options)
                ?? throw new InvalidDataException(VisualCodeLocalizer.T("Serialization.InvalidData"));
            return document;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            throw new InvalidDataException(VisualCodeLocalizer.T("Serialization.InvalidData"), ex);
        }
    }

    private static string ReadField(string text, string name)
    {
        using var reader = new StringReader(text);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            var separator = line.IndexOf('#');
            if (separator <= 0)
                continue;
            if (line[..separator].Equals(name, StringComparison.OrdinalIgnoreCase))
                return line[(separator + 1)..].Trim();
        }

        return string.Empty;
    }

    private static string Escape(string value)
    {
        return value.Replace("\r", "\\r", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal);
    }
}
