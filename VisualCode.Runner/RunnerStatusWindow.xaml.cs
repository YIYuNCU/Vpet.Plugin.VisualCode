using System.Collections.ObjectModel;
using System.Windows;
using VisualCode.Core.Runtime;

namespace VisualCode.Runner;

public partial class RunnerStatusWindow : Window
{
    public RunnerStatusWindow(IEnumerable<LoadedVisualCodeScript> scripts, VisualCodeRuntimeLog log)
    {
        InitializeComponent();
        DataContext = new RunnerStatusViewModel(scripts, log);
    }
}

public sealed class RunnerStatusViewModel
{
    public RunnerStatusViewModel(IEnumerable<LoadedVisualCodeScript> scripts, VisualCodeRuntimeLog log)
    {
        Scripts = new ObservableCollection<LoadedVisualCodeScript>(scripts);
        LogEntries = log.Entries;
    }

    public ObservableCollection<LoadedVisualCodeScript> Scripts { get; }

    public ObservableCollection<VisualCodeLogEntry> LogEntries { get; }
}
