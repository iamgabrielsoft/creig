using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Core.Time;

namespace CreigPlay.Playback.Engine.Timeline;

public sealed class LinearTimelineEstimator : ITrackTimelineEstimator
{
    public TimeSpan EstimatePosition(PlaybackProgress sample, DateTimeOffset nowUtc, double playbackRate = 1.0)
    {
        if (!sample.IsPlaying)
            return TimelineMath.Clamp(sample.Position, TimeSpan.Zero, sample.Duration > TimeSpan.Zero ? sample.Duration : TimeSpan.MaxValue);

        var elapsed = nowUtc - sample.SampledAt;
        if (elapsed < TimeSpan.Zero)
            elapsed = TimeSpan.Zero;

        var rate = playbackRate > 0 ? playbackRate : 1.0;
        var estimated = sample.Position + TimeSpan.FromSeconds(elapsed.TotalSeconds * rate);
        return sample.Duration > TimeSpan.Zero
            ? TimelineMath.Clamp(estimated, TimeSpan.Zero, sample.Duration)
            : TimelineMath.Max(estimated, TimeSpan.Zero);
    }
}
