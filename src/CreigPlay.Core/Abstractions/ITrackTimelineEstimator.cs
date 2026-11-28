using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ITrackTimelineEstimator
{
    TimeSpan EstimatePosition(PlaybackProgress sample, DateTimeOffset nowUtc, double playbackRate = 1.0);
}
