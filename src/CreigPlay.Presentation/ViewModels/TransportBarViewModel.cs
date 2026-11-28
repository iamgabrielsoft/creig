using System.Windows.Input;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class TransportBarViewModel : ViewModelBase
{
    private bool _isPlaying;
    private bool _isLocked;
    private bool _isSettingsOpen;
    private string _trackSummary = string.Empty;

    public TransportBarViewModel(
        Action onPrevious,
        Action onPlayPause,
        Action onNext,
        Action onRefresh,
        Action onToggleLock,
        Action onHide)
    {
        PreviousCommand = new RelayCommand(onPrevious);
        PlayPauseCommand = new RelayCommand(onPlayPause);
        NextCommand = new RelayCommand(onNext);
        RefreshLyricsCommand = new RelayCommand(onRefresh);
        ToggleLockCommand = new RelayCommand(onToggleLock);
        HideCommand = new RelayCommand(onHide);
        ToggleSettingsCommand = new RelayCommand(() => IsSettingsOpen = !IsSettingsOpen);
    }

    public ICommand PreviousCommand { get; }
    public ICommand PlayPauseCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand RefreshLyricsCommand { get; }
    public ICommand ToggleLockCommand { get; }
    public ICommand HideCommand { get; }
    public ICommand ToggleSettingsCommand { get; }

    public bool IsPlaying
    {
        get => _isPlaying;
        set => SetProperty(ref _isPlaying, value);
    }

    public bool IsLocked
    {
        get => _isLocked;
        set => SetProperty(ref _isLocked, value);
    }

    public bool IsSettingsOpen
    {
        get => _isSettingsOpen;
        set => SetProperty(ref _isSettingsOpen, value);
    }

    public string TrackSummary
    {
        get => _trackSummary;
        set => SetProperty(ref _trackSummary, value);
    }
}
