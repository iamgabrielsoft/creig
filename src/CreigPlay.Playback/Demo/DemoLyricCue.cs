namespace CreigPlay.Playback.Engine.Demo;

public sealed record DemoLyricCue(TimeSpan At, string Text)
{
    public DemoLyricCue(double seconds, string text)
        : this(TimeSpan.FromSeconds(seconds), text)
    {
    }
}
