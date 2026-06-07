namespace VisualCode.Core.Runtime;

public sealed class VisualCodeEventContext
{
    public string EventName { get; init; } = string.Empty;

    public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);
}
