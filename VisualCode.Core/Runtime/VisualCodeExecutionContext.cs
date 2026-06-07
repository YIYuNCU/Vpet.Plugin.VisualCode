namespace VisualCode.Core.Runtime;

public sealed class VisualCodeExecutionContext
{
    public required string ScriptName { get; init; }

    public required string ModName { get; init; }

    public required VisualCodeCapabilityRegistry Capabilities { get; init; }

    public required VisualCodeRuntimeLog Log { get; init; }

    public VisualCodeEventContext Event { get; init; } = new();

    public Dictionary<string, string> Variables { get; } = new(StringComparer.OrdinalIgnoreCase);

    public CancellationToken CancellationToken { get; init; }

    public bool StopRequested { get; set; }

    public string Resolve(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var resolved = value;
        foreach (var variable in Variables)
            resolved = resolved.Replace("{" + variable.Key + "}", variable.Value, StringComparison.OrdinalIgnoreCase);
        foreach (var item in Event.Values)
            resolved = resolved.Replace("{event." + item.Key + "}", item.Value, StringComparison.OrdinalIgnoreCase);
        resolved = resolved.Replace("{mod}", ModName, StringComparison.OrdinalIgnoreCase);
        return resolved;
    }
}
