namespace CreigPlay.Playback.Engine.Demo;

public sealed class DemoPlaybackSession
{
    private readonly IReadOnlyList<DemoTrackDefinition> _tracks;
    private int _trackIndex;
    private bool _isPlaying = true;
    private TimeSpan _position;
    private double _offsetSeconds;

    public DemoPlaybackSession(IReadOnlyList<DemoTrackDefinition>? tracks = null)
    {
        _tracks = tracks is { Count: > 0 } ? tracks : DemoTrackCatalog.DefaultTracks;
    }

    public DemoTrackDefinition CurrentTrack => _tracks[_trackIndex];

    public DemoClockState State => new(_trackIndex, _isPlaying, _position, _offsetSeconds);

    public void Advance(TimeSpan delta)
    {
        if (!_isPlaying || delta <= TimeSpan.Zero)
            return;

        _position += delta;
        if (_position >= CurrentTrack.Duration)
        {
            _trackIndex = (_trackIndex + 1) % _tracks.Count;
            _position = TimeSpan.Zero;
        }
    }

    public void TogglePlayback() => _isPlaying = !_isPlaying;

    public void NextTrack()
    {
        _trackIndex = (_trackIndex + 1) % _tracks.Count;
        _position = TimeSpan.Zero;
    }

    public void PreviousTrack()
    {
        if (_position <= TimeSpan.FromSeconds(3))
            _trackIndex = (_trackIndex - 1 + _tracks.Count) % _tracks.Count;

        _position = TimeSpan.Zero;
    }

    public void SetOffset(double offsetSeconds) => _offsetSeconds = offsetSeconds;
}
