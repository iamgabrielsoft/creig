namespace CreigPlay.Playback.Engine.Demo;

public sealed record DemoClockState(
    int TrackIndex,
    bool IsPlaying,
    TimeSpan Position,
    double OffsetSeconds);
