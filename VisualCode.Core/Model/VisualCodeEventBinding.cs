namespace VisualCode.Core.Model;

public sealed class VisualCodeEventBinding
{
    public VisualCodeEventType Type { get; set; } = VisualCodeEventType.Manual;

    public int IntervalSeconds { get; set; } = 60;
}
