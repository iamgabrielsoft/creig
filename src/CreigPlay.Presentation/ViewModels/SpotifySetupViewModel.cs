using System.Windows.Input;
using CreigPlay.Playback.Engine.Spotify.Auth;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class SpotifySetupViewModel : ViewModelBase
{
    private bool _copied;
    private string _errorMessage = string.Empty;

    public SpotifySetupViewModel(IClipboardService clipboard, IBrowserLauncher browserLauncher)
    {
        CopyCallbackCommand = new RelayCommand(() =>
        {
            if (clipboard.TrySetText(CallbackUri))
            {
                Copied = true;
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = "Unable to copy callback URI to clipboard.";
            }
        });

        OpenDashboardCommand = new RelayCommand(() =>
        {
            if (!browserLauncher.TryOpenUrl(DashboardUrl, out var error))
                ErrorMessage = error ?? "Unable to open browser.";
        });
    }

    public string CallbackUri => SpotifyEndpoints.DefaultRedirectUri;
    public string DashboardUrl => "https://developer.spotify.com/dashboard";
    public ICommand CopyCallbackCommand { get; }
    public ICommand OpenDashboardCommand { get; }

    public bool Copied
    {
        get => _copied;
        private set => SetProperty(ref _copied, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }
}
