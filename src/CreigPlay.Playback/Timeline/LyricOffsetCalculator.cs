using CreigPlay.Core.Time;

namespace CreigPlay.Playback.Engine.Timeline;

public static class LyricOffsetCalculator
{
    public static TimeSpan Apply(TimeSpan position, double offsetSeconds) =>
        TimelineMath.Max(position + TimeSpan.FromSeconds(offsetSeconds), TimeSpan.Zero);
}
