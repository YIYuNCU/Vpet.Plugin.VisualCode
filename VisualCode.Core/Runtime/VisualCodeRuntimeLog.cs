using System.Collections.ObjectModel;
using VisualCode.Core.Localization;

namespace VisualCode.Core.Runtime;

public sealed class VisualCodeRuntimeLog
{
    public ObservableCollection<VisualCodeLogEntry> Entries { get; } = new();

    public void Info(string scriptName, string message)
    {
        Add("Info", scriptName, message);
    }

    public void Warning(string scriptName, string message)
    {
        Add("Warning", scriptName, message);
    }

    public void Error(string scriptName, string message)
    {
        Add("Error", scriptName, message);
    }

    private void Add(string level, string scriptName, string message)
    {
        Entries.Add(new VisualCodeLogEntry
        {
            Level = VisualCodeLocalizer.T($"Runtime.Log.{level}"),
            ScriptName = scriptName,
            Message = message
        });
    }
}
