using System.Globalization;
using VisualCode.Core.Model;

namespace VisualCode.Core.Localization;

public static class VisualCodeLocalizer
{
    private static readonly Dictionary<string, string> ZhHans = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Language.Name"] = "简体中文",
        ["Validation.Level.Error"] = "错误",
        ["Validation.Level.Warning"] = "警告",
        ["Validation.Level.Info"] = "信息",
        ["Validation.FormatTooNew"] = "脚本格式 {0} 高于当前运行时支持的版本。",
        ["Validation.ScriptNameRequired"] = "脚本名称不能为空。",
        ["Validation.IntervalMustBePositive"] = "间隔脚本必须设置大于 0 的执行间隔。",
        ["Validation.CapabilityNotRegistered"] = "能力 '{0}' 未注册。",
        ["Validation.ArgumentRequired"] = "参数 '{0}' 是必填项。",
        ["Serialization.MissingDataField"] = "VisualCode 脚本缺少 data 字段。",
        ["Serialization.InvalidData"] = "VisualCode 脚本数据无效。",
        ["Runtime.UnknownCapability"] = "未知的 VisualCode 能力 '{0}'。",
        ["Runtime.UnsupportedBlockKind"] = "不支持的积木类型 '{0}'。",
        ["Runtime.Log.Info"] = "信息",
        ["Runtime.Log.Warning"] = "警告",
        ["Runtime.Log.Error"] = "错误",
        ["Runtime.ScriptLoadedFromMod"] = "已从 {0} 加载。",
        ["Runtime.FoodNotFound"] = "未找到物品 '{0}'。",
        ["Runtime.ItemAdded"] = "已添加 {0} 个 {1}。",
        ["Runtime.ItemTaken"] = "已使用物品 {0}。",
        ["Capability.vpet.say"] = "说话",
        ["Capability.vpet.displayAnimation"] = "播放动画",
        ["Capability.vpet.showBetterBuy"] = "打开商店",
        ["Capability.vpet.showSetting"] = "打开设置",
        ["Capability.vpet.showGallery"] = "打开图库",
        ["Capability.vpet.addItem"] = "添加物品",
        ["Capability.vpet.takeItemByName"] = "按名称使用物品",
        ["Capability.vpet.log"] = "记录日志",
        ["Capability.vpet.hashCheckOff"] = "标记存档已修改",
        ["Editor.Title"] = "VisualCode 编辑器",
        ["Editor.NewMod"] = "新建 Mod",
        ["Editor.OpenMod"] = "打开 Mod",
        ["Editor.NewScript"] = "新建脚本",
        ["Editor.Save"] = "保存",
        ["Editor.Validate"] = "校验",
        ["Editor.Export"] = "导出",
        ["Editor.Scripts"] = "脚本",
        ["Editor.ScriptProperties"] = "脚本属性",
        ["Editor.Name"] = "名称",
        ["Editor.Event"] = "事件",
        ["Editor.Interval"] = "间隔",
        ["Editor.Validation"] = "校验结果",
        ["Editor.Ready"] = "就绪。",
        ["Editor.ChooseNewModPath"] = "选择新 Mod 的 info.lps 路径",
        ["Editor.OpenVPetModInfo"] = "打开 VPet Mod 的 info.lps",
        ["Editor.ModInfoFilter"] = "VPet Mod 信息|info.lps",
        ["Editor.NewModName"] = "VisualCode Mod",
        ["Editor.NewModIntro"] = "由 VisualCode 创建",
        ["Editor.CreatedNewMod"] = "已创建新 Mod。",
        ["Editor.OpenedMod"] = "已打开 {0}。",
        ["Editor.OpenOrCreateModFirst"] = "请先打开或创建一个 Mod。",
        ["Editor.ExportComplete"] = "导出完成。请将此 Mod 放入 VPet 的 mod 目录，并启用 VisualCodeRunner。",
        ["Editor.SavedScript"] = "已保存 {0}。",
        ["Editor.ValidationOk"] = "通过",
        ["Editor.DefaultSafeFileName"] = "脚本",
        ["Script.DefaultName"] = "点击说话",
        ["Script.DefaultSayText"] = "你好呀",
        ["Runner.Title"] = "VisualCode 运行器",
        ["Runner.Scripts"] = "脚本",
        ["Runner.Column.Script"] = "脚本",
        ["Runner.Column.Mod"] = "Mod",
        ["Runner.Column.Event"] = "事件",
        ["Runner.Column.Runnable"] = "可运行",
        ["Runner.Column.LastRun"] = "上次运行",
        ["Runner.Column.Errors"] = "错误次数",
        ["Runner.Column.LastError"] = "最近错误",
        ["Runner.Log"] = "日志",
        ["Event.GameLoaded"] = "游戏加载完成",
        ["Event.PluginLoaded"] = "插件加载完成",
        ["Event.Interval"] = "定时执行",
        ["Event.NewDay"] = "新的一天",
        ["Event.TakeItem"] = "使用物品",
        ["Event.TouchHead"] = "摸头",
        ["Event.TouchBody"] = "摸身体",
        ["Event.Manual"] = "手动"
    };

    private static readonly Dictionary<string, string> En = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Language.Name"] = "English",
        ["Validation.Level.Error"] = "Error",
        ["Validation.Level.Warning"] = "Warning",
        ["Validation.Level.Info"] = "Info",
        ["Validation.FormatTooNew"] = "Script format {0} is newer than this runtime supports.",
        ["Validation.ScriptNameRequired"] = "Script name is required.",
        ["Validation.IntervalMustBePositive"] = "Interval scripts must use a positive interval.",
        ["Validation.CapabilityNotRegistered"] = "Capability '{0}' is not registered.",
        ["Validation.ArgumentRequired"] = "Argument '{0}' is required.",
        ["Serialization.MissingDataField"] = "VisualCode script is missing data field.",
        ["Serialization.InvalidData"] = "VisualCode script data is invalid.",
        ["Runtime.UnknownCapability"] = "Unknown VisualCode capability '{0}'.",
        ["Runtime.UnsupportedBlockKind"] = "Unsupported block kind '{0}'.",
        ["Runtime.Log.Info"] = "Info",
        ["Runtime.Log.Warning"] = "Warning",
        ["Runtime.Log.Error"] = "Error",
        ["Runtime.ScriptLoadedFromMod"] = "Loaded from {0}.",
        ["Runtime.FoodNotFound"] = "Food '{0}' was not found.",
        ["Runtime.ItemAdded"] = "Added {0} x {1}.",
        ["Runtime.ItemTaken"] = "Took item {0}.",
        ["Capability.vpet.say"] = "Say",
        ["Capability.vpet.displayAnimation"] = "Display Animation",
        ["Capability.vpet.showBetterBuy"] = "Show Better Buy",
        ["Capability.vpet.showSetting"] = "Show Setting",
        ["Capability.vpet.showGallery"] = "Show Gallery",
        ["Capability.vpet.addItem"] = "Add Item",
        ["Capability.vpet.takeItemByName"] = "Take Item By Name",
        ["Capability.vpet.log"] = "Log",
        ["Capability.vpet.hashCheckOff"] = "Hash Check Off",
        ["Editor.Title"] = "VisualCode Editor",
        ["Editor.NewMod"] = "New Mod",
        ["Editor.OpenMod"] = "Open Mod",
        ["Editor.NewScript"] = "New Script",
        ["Editor.Save"] = "Save",
        ["Editor.Validate"] = "Validate",
        ["Editor.Export"] = "Export",
        ["Editor.Scripts"] = "Scripts",
        ["Editor.ScriptProperties"] = "Script Properties",
        ["Editor.Name"] = "Name",
        ["Editor.Event"] = "Event",
        ["Editor.Interval"] = "Interval",
        ["Editor.Validation"] = "Validation",
        ["Editor.Ready"] = "Ready.",
        ["Editor.ChooseNewModPath"] = "Choose a new mod info.lps path",
        ["Editor.OpenVPetModInfo"] = "Open VPet mod info.lps",
        ["Editor.ModInfoFilter"] = "VPet mod info|info.lps",
        ["Editor.NewModName"] = "VisualCode Mod",
        ["Editor.NewModIntro"] = "Created by VisualCode",
        ["Editor.CreatedNewMod"] = "Created new mod.",
        ["Editor.OpenedMod"] = "Opened {0}.",
        ["Editor.OpenOrCreateModFirst"] = "Open or create a mod first.",
        ["Editor.ExportComplete"] = "Export complete. Copy this mod into VPet's mod directory and enable VisualCodeRunner.",
        ["Editor.SavedScript"] = "Saved {0}.",
        ["Editor.ValidationOk"] = "OK",
        ["Editor.DefaultSafeFileName"] = "script",
        ["Script.DefaultName"] = "Click To Say",
        ["Script.DefaultSayText"] = "Hello",
        ["Runner.Title"] = "VisualCode Runner",
        ["Runner.Scripts"] = "Scripts",
        ["Runner.Column.Script"] = "Script",
        ["Runner.Column.Mod"] = "Mod",
        ["Runner.Column.Event"] = "Event",
        ["Runner.Column.Runnable"] = "Runnable",
        ["Runner.Column.LastRun"] = "Last Run",
        ["Runner.Column.Errors"] = "Errors",
        ["Runner.Column.LastError"] = "Last Error",
        ["Runner.Log"] = "Log",
        ["Event.GameLoaded"] = "Game Loaded",
        ["Event.PluginLoaded"] = "Plugin Loaded",
        ["Event.Interval"] = "Interval",
        ["Event.NewDay"] = "New Day",
        ["Event.TakeItem"] = "Take Item",
        ["Event.TouchHead"] = "Touch Head",
        ["Event.TouchBody"] = "Touch Body",
        ["Event.Manual"] = "Manual"
    };

    public static VisualCodeLanguage Language { get; set; } = VisualCodeLanguage.ZhHans;

    public static string T(string key)
    {
        var dictionary = Language == VisualCodeLanguage.En ? En : ZhHans;
        return dictionary.TryGetValue(key, out var value) ? value : key;
    }

    public static string T(string key, params object?[] args)
    {
        return string.Format(CultureInfo.CurrentCulture, T(key), args);
    }

    public static string Event(VisualCodeEventType eventType)
    {
        return T($"Event.{eventType}");
    }

    public static string Capability(string capabilityId)
    {
        return T($"Capability.{capabilityId}");
    }
}
