using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Timers;
using VisualCode.Core.Localization;
using VisualCode.Core.Model;
using VisualCode.Core.Runtime;
using VisualCode.Core.Validation;
using VPet_Simulator.Windows.Interface;
using static VPet_Simulator.Core.GraphInfo;
using Timer = System.Timers.Timer;

namespace VisualCode.Runner;

public sealed class VisualCodeRunnerPlugin : MainPlugin
{
    private readonly VisualCodeCapabilityRegistry _capabilities;
    private readonly VisualCodeInterpreter _interpreter = new();
    private readonly List<LoadedVisualCodeScript> _scripts = new();
    private readonly List<Timer> _timers = new();
    private readonly VisualCodeRuntimeLog _log = new();
    private RunnerStatusWindow? _statusWindow;
    private bool _pluginLoadedExecuted;

    public override string PluginName => "VisualCodeRunner";

    public VisualCodeRunnerPlugin(IMainWindow mainwin)
        : base(mainwin)
    {
        _capabilities = VPetCapabilityRegistryFactory.Create(mainwin, _log);
    }

    public override void LoadPlugin()
    {
        LoadScripts();
        BindEvents();
        ExecuteEvent(VisualCodeEventType.PluginLoaded, new VisualCodeEventContext { EventName = "PluginLoaded" });
        _pluginLoadedExecuted = true;
    }

    public override void GameLoaded()
    {
        if (!_pluginLoadedExecuted)
            ExecuteEvent(VisualCodeEventType.PluginLoaded, new VisualCodeEventContext { EventName = "PluginLoaded" });

        ExecuteEvent(VisualCodeEventType.GameLoaded, new VisualCodeEventContext { EventName = "GameLoaded" });
    }

    public override void EndGame()
    {
        foreach (var timer in _timers)
        {
            timer.Stop();
            timer.Dispose();
        }
        _timers.Clear();
    }

    public override void Setting()
    {
        MW.Dispatcher.Invoke(() =>
        {
            if (_statusWindow is null)
            {
                _statusWindow = new RunnerStatusWindow(_scripts, _log);
                _statusWindow.Closed += (_, _) => _statusWindow = null;
                MW.Windows.Add(_statusWindow);
                _statusWindow.Show();
            }
            else
            {
                _statusWindow.Activate();
            }
        });
    }

    private void LoadScripts()
    {
        _scripts.Clear();
        var validator = new VisualCodeValidator(_capabilities);

        foreach (var mod in MW.OnModInfo)
        {
            var scriptsPath = Path.Combine(mod.Path.FullName, "visualcode", "scripts");
            if (!Directory.Exists(scriptsPath))
                continue;

            foreach (var scriptPath in Directory.EnumerateFiles(scriptsPath, "*.vclps", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    var document = VisualCodeScriptDocument.Load(scriptPath);
                    var messages = validator.Validate(document);
                    var loaded = new LoadedVisualCodeScript(mod.Name, scriptPath, document);
                    loaded.ValidationMessages.AddRange(messages.Select(x => x.ToString()));
                    loaded.IsRunnable = document.Enabled && !messages.Any(x => x.Level.Equals("Error", StringComparison.OrdinalIgnoreCase));
                    _scripts.Add(loaded);

                    if (loaded.IsRunnable)
                        _log.Info(document.Name, VisualCodeLocalizer.T("Runtime.ScriptLoadedFromMod", mod.Name));
                    else
                        _log.Warning(document.Name, string.Join(Environment.NewLine, loaded.ValidationMessages));
                }
                catch (Exception ex)
                {
                    _log.Error(Path.GetFileNameWithoutExtension(scriptPath), ex.Message);
                }
            }
        }
    }

    private void BindEvents()
    {
        MW.Event_NewDay += () => ExecuteEvent(VisualCodeEventType.NewDay, new VisualCodeEventContext { EventName = "NewDay" });
        MW.Event_TakeItem += food =>
        {
            var context = new VisualCodeEventContext { EventName = "TakeItem" };
            context.Values["itemName"] = food.Name ?? string.Empty;
            context.Values["itemType"] = food.Type.ToString();
            context.Values["itemGraph"] = food.GetGraph();
            ExecuteEvent(VisualCodeEventType.TakeItem, context);
        };

        MW.Main.Event_TouchHead += () => ExecuteEvent(VisualCodeEventType.TouchHead, new VisualCodeEventContext { EventName = "TouchHead" });
        MW.Main.Event_TouchBody += () => ExecuteEvent(VisualCodeEventType.TouchBody, new VisualCodeEventContext { EventName = "TouchBody" });

        foreach (var script in _scripts.Where(x => x.IsRunnable && x.Document.Event.Type == VisualCodeEventType.Interval))
        {
            var interval = Math.Max(1, script.Document.Event.IntervalSeconds);
            var timer = new Timer(interval * 1000)
            {
                AutoReset = true,
                Enabled = true
            };
            timer.Elapsed += (_, _) => ExecuteScript(script, new VisualCodeEventContext { EventName = "Interval" });
            _timers.Add(timer);
        }
    }

    private void ExecuteEvent(VisualCodeEventType eventType, VisualCodeEventContext eventContext)
    {
        foreach (var script in _scripts.Where(x => x.IsRunnable && x.Document.Event.Type == eventType))
            ExecuteScript(script, eventContext);
    }

    private void ExecuteScript(LoadedVisualCodeScript loaded, VisualCodeEventContext eventContext)
    {
        if (loaded.ConsecutiveErrors >= 3)
            return;

        _ = Task.Run(async () =>
        {
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var context = new VisualCodeExecutionContext
                {
                    ScriptName = loaded.Document.Name,
                    ModName = loaded.ModName,
                    Capabilities = _capabilities,
                    Log = _log,
                    Event = eventContext,
                    CancellationToken = timeout.Token
                };

                await _interpreter.ExecuteAsync(loaded.Document, context).ConfigureAwait(false);
                loaded.LastRun = DateTime.Now;
                loaded.ConsecutiveErrors = 0;
                loaded.LastError = string.Empty;
            }
            catch (Exception ex)
            {
                loaded.ConsecutiveErrors++;
                loaded.LastError = ex.Message;
                _log.Error(loaded.Document.Name, ex.Message);
            }
        });
    }
}
