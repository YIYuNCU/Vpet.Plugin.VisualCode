using VisualCode.Core.Localization;

namespace VisualCode.Core.Validation;

public sealed class VisualCodeValidationMessage
{
    public string Level { get; init; } = "Error";

    public string Message { get; init; } = string.Empty;

    public string BlockId { get; init; } = string.Empty;

    public override string ToString()
    {
        var level = VisualCodeLocalizer.T($"Validation.Level.{Level}");
        return string.IsNullOrWhiteSpace(BlockId) ? $"{level}: {Message}" : $"{level}: {Message} ({BlockId})";
    }
}
