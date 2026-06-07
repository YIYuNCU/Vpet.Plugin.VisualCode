namespace VisualCode.Core.Validation;

public sealed class VisualCodeValidationMessage
{
    public string Level { get; init; } = "Error";

    public string Message { get; init; } = string.Empty;

    public string BlockId { get; init; } = string.Empty;

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(BlockId) ? $"{Level}: {Message}" : $"{Level}: {Message} ({BlockId})";
    }
}
