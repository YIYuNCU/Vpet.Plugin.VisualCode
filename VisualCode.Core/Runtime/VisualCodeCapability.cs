namespace VisualCode.Core.Runtime;

public sealed class VisualCodeCapability
{
    public required string Id { get; init; }

    public required string DisplayName { get; init; }

    public bool IsSensitive { get; init; }

    public required Func<VisualCodeExecutionContext, IReadOnlyDictionary<string, string>, Task> ExecuteAsync { get; init; }
}
