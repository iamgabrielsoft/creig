using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Core.Time;

namespace CreigPlay.Playback.Engine.Spotify.Polling;

public sealed class SpotifyRateLimitTracker
{
    private readonly IRateLimitRepository? _repository;
    private readonly IClock _clock;
    private RateLimitWindow? _window;

    public SpotifyRateLimitTracker(IRateLimitRepository? repository = null, IClock? clock = null)
    {
        _repository = repository;
        _clock = clock ?? SystemClock.Instance;
        _window = _repository?.Load();
    }

    public bool IsLimited => _window is not null && _window.IsBlocked(_clock.UtcNow);

    public TimeSpan Remaining => _window?.Remaining(_clock.UtcNow) ?? TimeSpan.Zero;

    public void Record(TimeSpan retryAfter, string? reason = null)
    {
        var delay = retryAfter > TimeSpan.Zero ? retryAfter : TimeSpan.FromSeconds(1);
        _window = new RateLimitWindow(_clock.UtcNow + delay, reason);
        _repository?.Save(_window);
    }

    public void Clear()
    {
        _window = null;
        _repository?.Clear();
    }
}
