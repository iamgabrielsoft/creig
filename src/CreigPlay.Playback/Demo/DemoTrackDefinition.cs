namespace CreigPlay.Playback.Engine.Demo;

public sealed record DemoTrackDefinition(
    string Title,
    string Artist,
    TimeSpan Duration,
    IReadOnlyList<DemoLyricCue> Cues);
