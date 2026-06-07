using System.Text.Json;
using System.Text.Json.Serialization;
using VisualCode.Core.Localization;
using VisualCode.Core.Serialization;

namespace VisualCode.Core.Model;

public sealed class VisualCodeScriptDocument
{
    public const int CurrentFormatVersion = 1;

    public int Version { get; set; } = CurrentFormatVersion;

    public string Name { get; set; } = VisualCodeLocalizer.T("Script.DefaultName");

    public bool Enabled { get; set; } = true;

    public VisualCodeEventBinding Event { get; set; } = new();

    public List<VisualCodeVariable> Variables { get; set; } = new();

    public List<string> RequiredCapabilities { get; set; } = new();

    public List<VisualCodeBlock> Blocks { get; set; } = new();

    public string BlocklyWorkspaceJson { get; set; } = string.Empty;

    public DateTime LastEdited { get; set; } = DateTime.Now;

    [JsonIgnore]
    public string SourcePath { get; set; } = string.Empty;

    public static VisualCodeScriptDocument CreateDefault()
    {
        return new VisualCodeScriptDocument
        {
            Name = VisualCodeLocalizer.T("Script.DefaultName"),
            Event = new VisualCodeEventBinding { Type = VisualCodeEventType.TouchHead },
            Blocks =
            [
                new VisualCodeBlock
                {
                    Kind = VisualCodeBlockKind.Say,
                    Arguments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["text"] = VisualCodeLocalizer.T("Script.DefaultSayText"),
                        ["force"] = "true"
                    }
                }
            ]
        };
    }

    public static VisualCodeScriptDocument Load(string path)
    {
        var document = VisualCodeLpsSerializer.Deserialize(File.ReadAllText(path, VisualCodeTextEncoding.Utf8));
        document.SourcePath = path;
        return document;
    }

    public void Save(string path)
    {
        LastEdited = DateTime.Now;
        Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
        File.WriteAllText(path, VisualCodeLpsSerializer.Serialize(this), VisualCodeTextEncoding.Utf8);
        SourcePath = path;
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(this, VisualCodeJson.Options);
    }
}
