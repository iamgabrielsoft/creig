using CreigPlay.Core.Models;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Mappers;

namespace CreigPlay.Presentation.ViewModels;

public sealed class TrackBannerViewModel : ViewModelBase
{
    private string _title = string.Empty;
    private string _artist = string.Empty;
    private string _header = string.Empty;
    private string _positionLabel = "0:00";
    private string _durationLabel = "0:00";
    private double _progressRatio;

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public string Artist
    {
        get => _artist;
        private set => SetProperty(ref _artist, value);
    }

    public string Header
    {
        get => _header;
        private set => SetProperty(ref _header, value);
    }

    public string PositionLabel
    {
        get => _positionLabel;
        private set => SetProperty(ref _positionLabel, value);
    }

    public string DurationLabel
    {
        get => _durationLabel;
        private set => SetProperty(ref _durationLabel, value);
    }

    public double ProgressRatio
    {
        get => _progressRatio;
        private set => SetProperty(ref _progressRatio, value);
    }

    public void Update(PlaybackStateSnapshot snapshot)
    {
        Title = snapshot.Track?.Title ?? string.Empty;
        Artist = snapshot.Track?.Artist ?? string.Empty;
        Header = PlaybackHeaderFormatter.Format(snapshot.Track);
        PositionLabel = TimeFormatter.FormatTrackTime(snapshot.Progress.Position);
        DurationLabel = TimeFormatter.FormatTrackTime(snapshot.Progress.Duration);
        ProgressRatio = snapshot.Progress.Ratio;
    }
}
