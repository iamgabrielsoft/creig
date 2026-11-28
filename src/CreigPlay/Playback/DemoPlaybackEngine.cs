using System.Diagnostics;
using System.Runtime.CompilerServices;
using CreigPlay.Playback.Engine.Demo;

namespace CreigPlay.Playback;

public sealed class DemoPlaybackEngine : IPlaybackEngine
{
    private readonly object _sync = new();
    private readonly DemoPlaybackSession _session = new(DemoTrackCatalog.DefaultTracks);
    private long _lastTimestamp = Stopwatch.GetTimestamp();

    public async IAsyncEnumerable<PlaybackFrame> WatchAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));

        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            PlaybackFrame frame;

            lock (_sync)
            {
                AdvancePosition();
                frame = CreateFrame();
            }

            yield return frame;
        }
    }

    public Task ExecuteAsync(
        PlayerCommand command,
        double value = 0,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_sync)
        {
            AdvancePosition();

            switch (command)
            {
                case PlayerCommand.TogglePlayback:
                    _session.TogglePlayback();
                    break;
                case PlayerCommand.PreviousTrack:
                    _session.PreviousTrack();
                    break;
                case PlayerCommand.NextTrack:
                    _session.NextTrack();
                    break;
                case PlayerCommand.SetLyricOffset:
                    _session.SetOffset(value);
                    break;
            }

            _lastTimestamp = Stopwatch.GetTimestamp();
        }

        return Task.CompletedTask;
    }

    private void AdvancePosition()
    {
        var now = Stopwatch.GetTimestamp();
        _session.Advance(Stopwatch.GetElapsedTime(_lastTimestamp, now));
        _lastTimestamp = now;
    }

    private PlaybackFrame CreateFrame()
    {
        var track = _session.CurrentTrack;
        var state = _session.State;
        var lyricPosition = state.Position + TimeSpan.FromSeconds(state.OffsetSeconds);
        var currentIndex = -1;

        for (var index = 0; index < track.Cues.Count; index++)
        {
            if (track.Cues[index].At <= lyricPosition)
                currentIndex = index;
            else
                break;
        }

        var currentLine = currentIndex >= 0 ? track.Cues[currentIndex].Text : "...";
        var nextLine = currentIndex + 1 < track.Cues.Count
            ? track.Cues[currentIndex + 1].Text
            : string.Empty;

        return new PlaybackFrame(
            track.Title,
            track.Artist,
            currentLine,
            nextLine,
            state.IsPlaying,
            state.Position,
            track.Duration);
    }
}
