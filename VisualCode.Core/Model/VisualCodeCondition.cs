using System.Text.Json.Serialization;

namespace VisualCode.Core.Model;

public sealed class VisualCodeCondition
{
    public VisualCodeConditionKind Kind { get; set; } = VisualCodeConditionKind.Always;

    public string Left { get; set; } = string.Empty;

    public string Right { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    [JsonExtensionData]
    public Dictionary<string, object?> ExtensionData { get; set; } = new();
}
