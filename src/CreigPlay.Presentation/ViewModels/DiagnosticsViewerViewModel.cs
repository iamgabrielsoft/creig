using System.Collections.ObjectModel;
using System.Windows.Input;
using CreigPlay.Core.Models;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class DiagnosticsViewerViewModel : ViewModelBase
{
    private bool _isRecording;

    public DiagnosticsViewerViewModel()
    {
        ClearCommand = new RelayCommand(() => Entries.Clear());
    }

    public ObservableCollection<DiagnosticEntry> Entries { get; } = new();
    public ICommand ClearCommand { get; }

    public bool IsRecording
    {
        get => _isRecording;
        set => SetProperty(ref _isRecording, value);
    }

    public void AddEntry(DiagnosticEntry entry)
    {
        if (!_isRecording)
            return;

        Entries.Add(entry);
        while (Entries.Count > 250)
            Entries.RemoveAt(0);
    }
}
