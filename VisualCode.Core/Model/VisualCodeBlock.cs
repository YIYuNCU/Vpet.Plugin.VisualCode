using System.Text.Json.Serialization;

namespace VisualCode.Core.Model;

public sealed class VisualCodeBlock
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public VisualCodeBlockKind Kind { get; set; } = VisualCodeBlockKind.Sequence;

    public Dictionary<string, string> Arguments { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public VisualCodeCondition? Condition { get; set; }

    public List<VisualCodeBlock> Children { get; set; } = new();

    public List<VisualCodeBlock> ElseChildren { get; set; } = new();

    [JsonExtensionData]
    public Dictionary<string, object?> ExtensionData { get; set; } = new();
}
