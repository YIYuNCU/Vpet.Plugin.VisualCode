using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using VisualCode.Core.Localization;
using VisualCode.Core.Model;
using VisualCode.Core.Runtime;
using VisualCode.Core.Serialization;
using VisualCode.Core.Validation;

namespace VisualCode.Editor;

public partial class MainWindow : Window
{
    private readonly EditorViewModel _viewModel = new();
    private readonly VisualCodeValidator _validator;
    private bool _webReady;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        _validator = new VisualCodeValidator(EditorCapabilityRegistry.Create());
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await InitializeWebViewAsync();
        if (_viewModel.Scripts.Count == 0)
            AddScript(VisualCodeScriptDocument.CreateDefault());
    }

    private async Task InitializeWebViewAsync()
    {
        await BlocklyWebView.EnsureCoreWebView2Async();
        BlocklyWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
        var htmlPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Blockly", "index.html");
        BlocklyWebView.Source = new Uri(htmlPath);
    }

    private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        using var payload = JsonDocument.Parse(e.WebMessageAsJson);
        var root = payload.RootElement;
        var type = root.GetProperty("type").GetString();
        switch (type)
        {
            case "ready":
                _webReady = true;
                SendSelectedScriptToWeb();
                break;
            case "changed":
                UpdateSelectedFromWeb(root);
                break;
        }
    }

    private void UpdateSelectedFromWeb(JsonElement root)
    {
        if (_viewModel.SelectedScript is null)
            return;

        var workspace = root.GetProperty("workspace").GetRawText();
        var blocks = root.GetProperty("script").GetProperty("blocks").GetRawText();
        _viewModel.SelectedScript.Document.BlocklyWorkspaceJson = workspace;
        _viewModel.SelectedScript.Document.Blocks =
            JsonSerializer.Deserialize<List<VisualCodeBlock>>(blocks, VisualCodeJson.Options) ?? [];
        _viewModel.SelectedScript.RefreshFromDocument();
    }

    private void NewMod_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = VisualCodeLocalizer.T("Editor.ChooseNewModPath"),
            Filter = VisualCodeLocalizer.T("Editor.ModInfoFilter"),
            FileName = "info.lps"
        };
        if (dialog.ShowDialog(this) != true)
            return;

        var modPath = Path.GetDirectoryName(dialog.FileName)!;
        Directory.CreateDirectory(modPath);
        File.WriteAllText(
            dialog.FileName,
            $"vupmod#{VisualCodeLocalizer.T("Editor.NewModName")}\nintro#{VisualCodeLocalizer.T("Editor.NewModIntro")}\nver#1\n",
            VisualCodeTextEncoding.Utf8);
        _viewModel.CurrentModPath = modPath;
        _viewModel.Scripts.Clear();
        AddScript(VisualCodeScriptDocument.CreateDefault());
        _viewModel.StatusText = VisualCodeLocalizer.T("Editor.CreatedNewMod");
    }

    private void OpenMod_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = VisualCodeLocalizer.T("Editor.OpenVPetModInfo"),
            Filter = VisualCodeLocalizer.T("Editor.ModInfoFilter")
        };
        if (dialog.ShowDialog(this) != true)
            return;

        OpenMod(Path.GetDirectoryName(dialog.FileName)!);
    }

    private void OpenMod(string modPath)
    {
        _viewModel.CurrentModPath = modPath;
        _viewModel.Scripts.Clear();
        var scriptsPath = Path.Combine(modPath, "visualcode", "scripts");
        if (Directory.Exists(scriptsPath))
        {
            foreach (var scriptPath in Directory.EnumerateFiles(scriptsPath, "*.vclps"))
                AddScript(VisualCodeScriptDocument.Load(scriptPath));
        }

        if (_viewModel.Scripts.Count == 0)
            AddScript(VisualCodeScriptDocument.CreateDefault());
        _viewModel.StatusText = VisualCodeLocalizer.T("Editor.OpenedMod", modPath);
    }

    private void NewScript_Click(object sender, RoutedEventArgs e)
    {
        AddScript(VisualCodeScriptDocument.CreateDefault());
    }

    private void SaveScript_Click(object sender, RoutedEventArgs e)
    {
        SaveSelectedScript();
    }

    private void ValidateScript_Click(object sender, RoutedEventArgs e)
    {
        ValidateSelectedScript();
    }

    private void ExportMod_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_viewModel.CurrentModPath))
        {
            MessageBox.Show(this, VisualCodeLocalizer.T("Editor.OpenOrCreateModFirst"));
            return;
        }

        foreach (var script in _viewModel.Scripts)
            SaveScript(script);
        _viewModel.StatusText = VisualCodeLocalizer.T("Editor.ExportComplete");
    }

    private void ScriptsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _viewModel.SelectedScript = ScriptsList.SelectedItem as ScriptListItem;
        SendSelectedScriptToWeb();
        ValidateSelectedScript();
    }

    private void AddScript(VisualCodeScriptDocument document)
    {
        var item = new ScriptListItem(document);
        _viewModel.Scripts.Add(item);
        ScriptsList.SelectedItem = item;
    }

    private void SaveSelectedScript()
    {
        if (_viewModel.SelectedScript is null)
            return;
        SaveScript(_viewModel.SelectedScript);
    }

    private void SaveScript(ScriptListItem item)
    {
        if (string.IsNullOrWhiteSpace(_viewModel.CurrentModPath))
        {
            MessageBox.Show(this, VisualCodeLocalizer.T("Editor.OpenOrCreateModFirst"));
            return;
        }

        item.ApplyToDocument();
        var scriptsPath = Path.Combine(_viewModel.CurrentModPath, "visualcode", "scripts");
        var fileName = MakeSafeFileName(item.Document.Name) + ".vclps";
        item.Document.Save(Path.Combine(scriptsPath, fileName));
        _viewModel.StatusText = VisualCodeLocalizer.T("Editor.SavedScript", item.Document.Name);
    }

    private void ValidateSelectedScript()
    {
        _viewModel.ValidationMessages.Clear();
        if (_viewModel.SelectedScript is null)
            return;

        _viewModel.SelectedScript.ApplyToDocument();
        foreach (var message in _validator.Validate(_viewModel.SelectedScript.Document))
            _viewModel.ValidationMessages.Add(message.ToString());
        if (_viewModel.ValidationMessages.Count == 0)
            _viewModel.ValidationMessages.Add(VisualCodeLocalizer.T("Editor.ValidationOk"));
    }

    private void SendSelectedScriptToWeb()
    {
        if (!_webReady || _viewModel.SelectedScript is null)
            return;

        var payload = JsonSerializer.Serialize(new
        {
            type = "load",
            script = _viewModel.SelectedScript.Document
        }, VisualCodeJson.Options);
        BlocklyWebView.CoreWebView2.PostWebMessageAsJson(payload);
    }

    private static string MakeSafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(safe) ? VisualCodeLocalizer.T("Editor.DefaultSafeFileName") : safe;
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        BlocklyWebView?.Dispose();
    }
}

public sealed class EditorViewModel : NotifyObject
{
    private string _currentModPath = string.Empty;
    private string _statusText = VisualCodeLocalizer.T("Editor.Ready");
    private ScriptListItem? _selectedScript;

    public EditorText Text { get; } = new();

    public ObservableCollection<ScriptListItem> Scripts { get; } = new();

    public ObservableCollection<string> ValidationMessages { get; } = new();

    public ObservableCollection<EventTypeOption> EventTypes { get; } =
        new(Enum.GetValues<VisualCodeEventType>().Select(x => new EventTypeOption(x)));

    public string CurrentModPath
    {
        get => _currentModPath;
        set => SetField(ref _currentModPath, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetField(ref _statusText, value);
    }

    public ScriptListItem? SelectedScript
    {
        get => _selectedScript;
        set => SetField(ref _selectedScript, value);
    }
}

public sealed class EditorText
{
    public string Title => VisualCodeLocalizer.T("Editor.Title");

    public string NewMod => VisualCodeLocalizer.T("Editor.NewMod");

    public string OpenMod => VisualCodeLocalizer.T("Editor.OpenMod");

    public string NewScript => VisualCodeLocalizer.T("Editor.NewScript");

    public string Save => VisualCodeLocalizer.T("Editor.Save");

    public string Validate => VisualCodeLocalizer.T("Editor.Validate");

    public string Export => VisualCodeLocalizer.T("Editor.Export");

    public string Scripts => VisualCodeLocalizer.T("Editor.Scripts");

    public string ScriptProperties => VisualCodeLocalizer.T("Editor.ScriptProperties");

    public string Name => VisualCodeLocalizer.T("Editor.Name");

    public string Event => VisualCodeLocalizer.T("Editor.Event");

    public string Interval => VisualCodeLocalizer.T("Editor.Interval");

    public string Validation => VisualCodeLocalizer.T("Editor.Validation");
}

public sealed class EventTypeOption
{
    public EventTypeOption(VisualCodeEventType value)
    {
        Value = value;
        DisplayName = VisualCodeLocalizer.Event(value);
    }

    public VisualCodeEventType Value { get; }

    public string DisplayName { get; }
}

public sealed class ScriptListItem : NotifyObject
{
    private string _name;
    private VisualCodeEventType _eventType;
    private int _intervalSeconds;

    public ScriptListItem(VisualCodeScriptDocument document)
    {
        Document = document;
        _name = document.Name;
        _eventType = document.Event.Type;
        _intervalSeconds = document.Event.IntervalSeconds;
    }

    public VisualCodeScriptDocument Document { get; }

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public VisualCodeEventType EventType
    {
        get => _eventType;
        set => SetField(ref _eventType, value);
    }

    public int IntervalSeconds
    {
        get => _intervalSeconds;
        set => SetField(ref _intervalSeconds, value);
    }

    public void ApplyToDocument()
    {
        Document.Name = Name;
        Document.Event.Type = EventType;
        Document.Event.IntervalSeconds = IntervalSeconds;
    }

    public void RefreshFromDocument()
    {
        Name = Document.Name;
        EventType = Document.Event.Type;
        IntervalSeconds = Document.Event.IntervalSeconds;
    }
}

public abstract class NotifyObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public static class EditorCapabilityRegistry
{
    public static VisualCodeCapabilityRegistry Create()
    {
        var registry = new VisualCodeCapabilityRegistry();
        foreach (var capability in new[]
        {
            "vpet.say",
            "vpet.displayAnimation",
            "vpet.showBetterBuy",
            "vpet.showSetting",
            "vpet.showGallery",
            "vpet.addItem",
            "vpet.takeItemByName",
            "vpet.log",
            "vpet.hashCheckOff"
        })
        {
            registry.Register(new VisualCodeCapability
            {
                Id = capability,
                DisplayName = VisualCodeLocalizer.Capability(capability),
                ExecuteAsync = (_, _) => Task.CompletedTask
            });
        }
        return registry;
    }
}
