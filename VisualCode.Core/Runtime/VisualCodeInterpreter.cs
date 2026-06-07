using VisualCode.Core.Localization;
using VisualCode.Core.Model;

namespace VisualCode.Core.Runtime;

public sealed class VisualCodeInterpreter
{
    public async Task ExecuteAsync(VisualCodeScriptDocument script, VisualCodeExecutionContext context)
    {
        foreach (var variable in script.Variables)
            context.Variables[variable.Name] = variable.Value;

        await ExecuteBlocksAsync(script.Blocks, context).ConfigureAwait(false);
    }

    private async Task ExecuteBlocksAsync(IEnumerable<VisualCodeBlock> blocks, VisualCodeExecutionContext context)
    {
        foreach (var block in blocks)
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            if (context.StopRequested)
                return;

            await ExecuteBlockAsync(block, context).ConfigureAwait(false);
        }
    }

    private async Task ExecuteBlockAsync(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        switch (block.Kind)
        {
            case VisualCodeBlockKind.Sequence:
                await ExecuteBlocksAsync(block.Children, context).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.Say:
                await context.Capabilities.ExecuteAsync("vpet.say", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.DisplayAnimation:
                await context.Capabilities.ExecuteAsync("vpet.displayAnimation", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.ShowBetterBuy:
                await context.Capabilities.ExecuteAsync("vpet.showBetterBuy", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.ShowSetting:
                await context.Capabilities.ExecuteAsync("vpet.showSetting", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.ShowGallery:
                await context.Capabilities.ExecuteAsync("vpet.showGallery", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.AddItem:
                await context.Capabilities.ExecuteAsync("vpet.addItem", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.TakeItemByName:
                await context.Capabilities.ExecuteAsync("vpet.takeItemByName", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.Log:
                await context.Capabilities.ExecuteAsync("vpet.log", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.HashCheckOff:
                await context.Capabilities.ExecuteAsync("vpet.hashCheckOff", context, ResolveArguments(block, context)).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.Wait:
                await WaitAsync(block, context).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.SetVariable:
                SetVariable(block, context);
                break;
            case VisualCodeBlockKind.ChangeVariable:
                ChangeVariable(block, context);
                break;
            case VisualCodeBlockKind.If:
                if (Evaluate(block.Condition, context))
                    await ExecuteBlocksAsync(block.Children, context).ConfigureAwait(false);
                else
                    await ExecuteBlocksAsync(block.ElseChildren, context).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.Repeat:
                await RepeatAsync(block, context).ConfigureAwait(false);
                break;
            case VisualCodeBlockKind.Stop:
                context.StopRequested = true;
                break;
            default:
                throw new InvalidOperationException(VisualCodeLocalizer.T("Runtime.UnsupportedBlockKind", block.Kind));
        }
    }

    private static async Task WaitAsync(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        var seconds = ReadInt(block.Arguments, "seconds", 1);
        seconds = Math.Clamp(seconds, 0, 3600);
        if (seconds > 0)
            await Task.Delay(TimeSpan.FromSeconds(seconds), context.CancellationToken).ConfigureAwait(false);
    }

    private async Task RepeatAsync(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        var count = ReadInt(block.Arguments, "count", 1);
        count = Math.Clamp(count, 0, 1000);
        for (var i = 0; i < count && !context.StopRequested; i++)
            await ExecuteBlocksAsync(block.Children, context).ConfigureAwait(false);
    }

    private static void SetVariable(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        var name = ReadString(block.Arguments, "name");
        if (string.IsNullOrWhiteSpace(name))
            return;
        context.Variables[name] = context.Resolve(ReadString(block.Arguments, "value"));
    }

    private static void ChangeVariable(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        var name = ReadString(block.Arguments, "name");
        if (string.IsNullOrWhiteSpace(name))
            return;

        var current = context.Variables.TryGetValue(name, out var currentText) && double.TryParse(currentText, out var c) ? c : 0;
        var delta = double.TryParse(context.Resolve(ReadString(block.Arguments, "delta")), out var d) ? d : 0;
        context.Variables[name] = (current + delta).ToString("0.###");
    }

    private static bool Evaluate(VisualCodeCondition? condition, VisualCodeExecutionContext context)
    {
        if (condition is null)
            return true;

        var left = context.Resolve(condition.Left);
        var right = context.Resolve(condition.Right);
        var value = context.Resolve(condition.Value);
        return condition.Kind switch
        {
            VisualCodeConditionKind.Always => true,
            VisualCodeConditionKind.Equals => string.Equals(left, right, StringComparison.OrdinalIgnoreCase),
            VisualCodeConditionKind.Contains => left.Contains(right, StringComparison.OrdinalIgnoreCase),
            VisualCodeConditionKind.GreaterThan => TryNumber(left) > TryNumber(right),
            VisualCodeConditionKind.LessThan => TryNumber(left) < TryNumber(right),
            VisualCodeConditionKind.ModEnabled => string.Equals(context.ModName, value, StringComparison.OrdinalIgnoreCase),
            VisualCodeConditionKind.EventItemNameEquals => string.Equals(GetEventValue(context, "itemName"), value, StringComparison.OrdinalIgnoreCase),
            VisualCodeConditionKind.EventItemTypeEquals => string.Equals(GetEventValue(context, "itemType"), value, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static Dictionary<string, string> ResolveArguments(VisualCodeBlock block, VisualCodeExecutionContext context)
    {
        return block.Arguments.ToDictionary(k => k.Key, v => context.Resolve(v.Value), StringComparer.OrdinalIgnoreCase);
    }

    private static string ReadString(IReadOnlyDictionary<string, string> arguments, string key, string fallback = "")
    {
        return arguments.TryGetValue(key, out var value) ? value : fallback;
    }

    private static int ReadInt(IReadOnlyDictionary<string, string> arguments, string key, int fallback)
    {
        return arguments.TryGetValue(key, out var value) && int.TryParse(value, out var result) ? result : fallback;
    }

    private static double TryNumber(string value)
    {
        return double.TryParse(value, out var result) ? result : 0;
    }

    private static string GetEventValue(VisualCodeExecutionContext context, string key)
    {
        return context.Event.Values.TryGetValue(key, out var value) ? value : string.Empty;
    }
}
