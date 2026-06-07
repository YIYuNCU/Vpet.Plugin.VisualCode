using System.Windows.Threading;
using VisualCode.Core.Localization;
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
            DisplayName = VisualCodeLocalizer.Capability("vpet.say"),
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
            DisplayName = VisualCodeLocalizer.Capability("vpet.displayAnimation"),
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
            DisplayName = VisualCodeLocalizer.Capability("vpet.showBetterBuy"),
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
            DisplayName = VisualCodeLocalizer.Capability("vpet.showSetting"),
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                var page = int.TryParse(Get(args, "page", "-1"), out var parsed) ? parsed : -1;
                mw.ShowSetting(page);
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.showGallery",
            DisplayName = VisualCodeLocalizer.Capability("vpet.showGallery"),
            ExecuteAsync = (_, _) => InvokeAsync(mw, mw.ShowGallery)
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.addItem",
            DisplayName = VisualCodeLocalizer.Capability("vpet.addItem"),
            IsSensitive = true,
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                mw.HashCheckOff();
                var name = Get(args, "name");
                var count = int.TryParse(Get(args, "count", "1"), out var parsed) ? Math.Max(1, parsed) : 1;
                var item = mw.Foods.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (item is null)
                    throw new InvalidOperationException(VisualCodeLocalizer.T("Runtime.FoodNotFound", name));
                var clone = item.Clone();
                clone.Count = count;
                mw.ItemsAdd(clone);
                log.Info(context.ScriptName, VisualCodeLocalizer.T("Runtime.ItemAdded", count, name));
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.takeItemByName",
            DisplayName = VisualCodeLocalizer.Capability("vpet.takeItemByName"),
            IsSensitive = true,
            ExecuteAsync = (context, args) => InvokeAsync(mw, () =>
            {
                mw.HashCheckOff();
                var name = Get(args, "name");
                var item = mw.Foods.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (item is null)
                    throw new InvalidOperationException(VisualCodeLocalizer.T("Runtime.FoodNotFound", name));
                mw.TakeItem(item);
                log.Info(context.ScriptName, VisualCodeLocalizer.T("Runtime.ItemTaken", name));
            })
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.log",
            DisplayName = VisualCodeLocalizer.Capability("vpet.log"),
            ExecuteAsync = (context, args) =>
            {
                log.Info(context.ScriptName, Get(args, "message"));
                return Task.CompletedTask;
            }
        });

        registry.Register(new VisualCodeCapability
        {
            Id = "vpet.hashCheckOff",
            DisplayName = VisualCodeLocalizer.Capability("vpet.hashCheckOff"),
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
