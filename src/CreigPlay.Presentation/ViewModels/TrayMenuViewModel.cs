using System.Windows.Input;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class TrayMenuViewModel : ViewModelBase
{
    private bool _isLocked;
    private bool _isOverlayVisible = true;

    public TrayMenuViewModel(
        Action onShowOverlay,
        Action onOpenSettings,
        Action onUnlock,
        Action onRefreshLyrics,
        Action onReauthorize,
        Action onExit)
    {
        ShowOverlayCommand = new RelayCommand(onShowOverlay);
        OpenSettingsCommand = new RelayCommand(onOpenSettings);
        UnlockCommand = new RelayCommand(onUnlock, () => _isLocked);
        RefreshLyricsCommand = new RelayCommand(onRefreshLyrics);
        ReauthorizeCommand = new RelayCommand(onReauthorize);
        ExitCommand = new RelayCommand(onExit);
    }

    public ICommand ShowOverlayCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public RelayCommand UnlockCommand { get; }
    public ICommand RefreshLyricsCommand { get; }
    public ICommand ReauthorizeCommand { get; }
    public ICommand ExitCommand { get; }

    public bool IsLocked
    {
        get => _isLocked;
        set
        {
            if (SetProperty(ref _isLocked, value))
                UnlockCommand.RaiseCanExecuteChanged();
        }
    }

    public bool IsOverlayVisible
    {
        get => _isOverlayVisible;
        set => SetProperty(ref _isOverlayVisible, value);
    }
}
