using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Enums;
using CreigPlay.Core.Time;

namespace CreigPlay.Playback.Engine.Sources;

public sealed class PlaybackStateMachine
{
    private readonly IClock _clock;
    private readonly List<PlaybackTransition> _history = new();

    public PlaybackStateMachine(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    public MediaConnectionState Current { get; private set; } = MediaConnectionState.Disconnected;

    public IReadOnlyList<PlaybackTransition> History => _history;

    public PlaybackTransition TransitionTo(MediaConnectionState next, string? reason = null)
    {
        var transition = new PlaybackTransition(Current, next, _clock.UtcNow, reason);
        Current = next;
        _history.Add(transition);
        return transition;
    }
}
