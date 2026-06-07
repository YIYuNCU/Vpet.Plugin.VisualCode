using VisualCode.Core.Localization;
using VisualCode.Core.Model;

namespace VisualCode.Runner;

public sealed class LoadedVisualCodeScript
{
    public LoadedVisualCodeScript(string modName, string path, VisualCodeScriptDocument document)
    {
        ModName = modName;
        Path = path;
        Document = document;
    }

    public string ModName { get; }

    public string Path { get; }

    public VisualCodeScriptDocument Document { get; }

    public string EventDisplayName => VisualCodeLocalizer.Event(Document.Event.Type);

    public bool IsRunnable { get; set; }

    public DateTime? LastRun { get; set; }

    public int ConsecutiveErrors { get; set; }

    public string LastError { get; set; } = string.Empty;

    public List<string> ValidationMessages { get; } = new();
}
