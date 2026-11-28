using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class PlaybackSourceSwitcherViewModel : ViewModelBase
{
    private string _selectedSource = "Spotify";
    private readonly Action<string> _onSourceSelected;

    public PlaybackSourceSwitcherViewModel(Action<string> onSourceSelected)
    {
        _onSourceSelected = onSourceSelected;
    }

    public string SelectedSource
    {
        get => _selectedSource;
        set
        {
            if (SetProperty(ref _selectedSource, value))
            {
                OnPropertyChanged(nameof(IsSpotifySelected));
                OnPropertyChanged(nameof(IsYouTubeMusicSelected));
                _onSourceSelected(value);
            }
        }
    }

    public bool IsSpotifySelected
    {
        get => string.Equals(_selectedSource, "Spotify", StringComparison.OrdinalIgnoreCase);
        set
        {
            if (value)
                SelectedSource = "Spotify";
        }
    }

    public bool IsYouTubeMusicSelected
    {
        get => string.Equals(_selectedSource, "YouTubeMusic", StringComparison.OrdinalIgnoreCase);
        set
        {
            if (value)
                SelectedSource = "YouTubeMusic";
        }
    }
}
