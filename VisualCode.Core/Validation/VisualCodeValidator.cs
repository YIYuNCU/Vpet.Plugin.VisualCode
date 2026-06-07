using VisualCode.Core.Model;
using VisualCode.Core.Localization;
using VisualCode.Core.Runtime;

namespace VisualCode.Core.Validation;

public sealed class VisualCodeValidator
{
    private readonly VisualCodeCapabilityRegistry _capabilities;

    public VisualCodeValidator(VisualCodeCapabilityRegistry capabilities)
    {
        _capabilities = capabilities;
    }

    public IReadOnlyList<VisualCodeValidationMessage> Validate(VisualCodeScriptDocument document)
    {
        var messages = new List<VisualCodeValidationMessage>();
        if (document.Version > VisualCodeScriptDocument.CurrentFormatVersion)
            messages.Add(Error(VisualCodeLocalizer.T("Validation.FormatTooNew", document.Version)));
        if (string.IsNullOrWhiteSpace(document.Name))
            messages.Add(Error(VisualCodeLocalizer.T("Validation.ScriptNameRequired")));
        if (document.Event.Type == VisualCodeEventType.Interval && document.Event.IntervalSeconds <= 0)
            messages.Add(Error(VisualCodeLocalizer.T("Validation.IntervalMustBePositive")));
        foreach (var block in document.Blocks)
            ValidateBlock(block, messages);
        return messages;
    }

    private void ValidateBlock(VisualCodeBlock block, List<VisualCodeValidationMessage> messages)
    {
        var capability = CapabilityFor(block.Kind);
        if (!string.IsNullOrEmpty(capability) && !_capabilities.Contains(capability))
            messages.Add(Error(VisualCodeLocalizer.T("Validation.CapabilityNotRegistered", capability), block.Id));

        switch (block.Kind)
        {
            case VisualCodeBlockKind.Say:
                Require(block, messages, "text");
                break;
            case VisualCodeBlockKind.DisplayAnimation:
                Require(block, messages, "name");
                break;
            case VisualCodeBlockKind.Wait:
                Require(block, messages, "seconds");
                break;
            case VisualCodeBlockKind.SetVariable:
                Require(block, messages, "name");
                break;
            case VisualCodeBlockKind.Repeat:
                Require(block, messages, "count");
                break;
        }

        foreach (var child in block.Children)
            ValidateBlock(child, messages);
        foreach (var child in block.ElseChildren)
            ValidateBlock(child, messages);
    }

    private static void Require(VisualCodeBlock block, List<VisualCodeValidationMessage> messages, string argument)
    {
        if (!block.Arguments.TryGetValue(argument, out var value) || string.IsNullOrWhiteSpace(value))
            messages.Add(Error(VisualCodeLocalizer.T("Validation.ArgumentRequired", argument), block.Id));
    }

    private static string CapabilityFor(VisualCodeBlockKind kind)
    {
        return kind switch
        {
            VisualCodeBlockKind.Say => "vpet.say",
            VisualCodeBlockKind.DisplayAnimation => "vpet.displayAnimation",
            VisualCodeBlockKind.ShowBetterBuy => "vpet.showBetterBuy",
            VisualCodeBlockKind.ShowSetting => "vpet.showSetting",
            VisualCodeBlockKind.ShowGallery => "vpet.showGallery",
            VisualCodeBlockKind.AddItem => "vpet.addItem",
            VisualCodeBlockKind.TakeItemByName => "vpet.takeItemByName",
            VisualCodeBlockKind.Log => "vpet.log",
            VisualCodeBlockKind.HashCheckOff => "vpet.hashCheckOff",
            _ => string.Empty
        };
    }

    private static VisualCodeValidationMessage Error(string message, string blockId = "")
    {
        return new VisualCodeValidationMessage { Level = "Error", Message = message, BlockId = blockId };
    }
}
