namespace VisualCode.Core.Runtime;

public sealed class VisualCodeLogEntry
{
    public DateTime Time { get; init; } = DateTime.Now;

    public string Level { get; init; } = "Info";

    public string ScriptName { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"[{Time:HH:mm:ss}] {Level} {ScriptName}: {Message}";
    }
}
