using System.Windows.Threading;
using VisualCode.Core.Runtime;
using VPet_Simulator.Windows.Interface;
using static VPet_Simulator.Core.GraphInfo;

namespace VisualCode.Runner;

public static class VPetCapabilityRegistryFactory
{
    public static VisualCodeCapabilityRegistry Create(IMainWindow mw, VisualCodeRuntimeLog log)
    {
        var registry = new VisualCodeCapabilityRegistry();

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.say",
            DisplayName = "Say",
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                var text = Get(args, "text");
                var force = bool.TryParse(Get(args, "force"), out var parsed) && parsed;
                var desc = Get(args, "desc");
                mw.Main.SayRnd(text, force, string.IsNullOrWhiteSpace(desc) ? null : desc);
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.displayAnimation",
            DisplayName = "Display Animation",
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                var name = Get(args, "name");
                var animatText = Get(args, "animat", "A_Start");
                if (!Enum.TryParse<AnimatType>(animatText, true, out var animat))
                    animat = AnimatType.A_Start;
                mw.Main.Display(name, animat);
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.showBetterBuy",
            DisplayName = "Show Better Buy",
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                var typeText = Get(args, "type", "Food");
                if (!Enum.TryParse<Food.FoodType>(typeText, true, out var type))
                    type = Food.FoodType.Food;
                mw.ShowBetterBuy(type);
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.showSetting",
            DisplayName = "Show Setting",
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                var page = int.TryParse(Get(args, "page", "-1"), out var parsed) ? parsed : -1;
                mw.ShowSetting(page);
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.showGallery",
            DisplayName = "Show Gallery",
            ExecuteAsync = (_, _) => InvokeAsync(mw, mw.ShowGallery)
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.addItem",
            DisplayName = "Add Item",
            IsSensitive = true,
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                mw.HashCheckOff();
                var name = Get(args, "name");
                var count = int.TryParse(Get(args, "count", "1"), out var parsed) ? Math.Max(1, parsed) : 1;
                var item = mw.Foods.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (item is null)
                    throw new InvalidOperationException($"Food '{name}' was not found.");
                var clone = item.Clone();
                clone.Count = count;
                mw.ItemsAdd(clone);
                log.Info(context.ScriptName, $"Added {count} x {name}.");
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.takeItemByName",
            DisplayName = "Take Item By Name",
            IsSensitive = true,
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                mw.HashCheckOff();
                var name = Get(args, "name");
                var item = mw.Foods.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (item is null)
                    throw new InvalidOperationException($"Food '{name}' was not found.");
                mw.TakeItem(item);
                log.Info(context.ScriptName, $"Took item {name}.");
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.log",
            DisplayName = "Log",
            ExecuteAsync = (context, args) =>
            {
                log.Info(context.ScriptName, Get(args, "message"));
                return Task.CompletedTask;
            }
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.hashCheckOff",
            DisplayName = "Hash Check Off",
            IsSensitive = true,
            ExecuteAsync = (_, _) => InvokeAsync(mw, mw.HashCheckOff)
        });

        return registry;
    }

    private static string Get(IReadOnlyDictionary<string, string> args, string key, string fallback = "")
    {
        return args.TryGetValue(key, out var value) ? value : fallback;
    }

    private static Task InvokeAsync(IMainWindow mw, Action action)
    {
        return mw.Dispatcher.InvokeAsync(action, DispatcherPriority.Normal).Task;
    }
}
