using CreigPlay.Core.Enums;

namespace CreigPlay.Playback.Engine.Sources;

public sealed record PlaybackTransition(
    MediaConnectionState From,
    MediaConnectionState To,
    DateTimeOffset OccurredAtUtc,
    string? Reason = null);
