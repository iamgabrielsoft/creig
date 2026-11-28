using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Timeline;
using CreigPlay.Storage.Core.Offsets;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class TrackOffsetTimelineIntegrationTests
{
    [Fact]
    public void StoredTrackOffset_ShiftsActiveLineSelection()
    {
        var store = new TrackOffsetStore();
        store.Set("Neon Horizon", "Midnight Drive", 2.0);

        var lines = new[]
        {
            new LyricLine(TimeSpan.FromSeconds(1), "Line 1"),
            new LyricLine(TimeSpan.FromSeconds(5), "Line 2")
        };

        var rawPosition = TimeSpan.FromSeconds(3.5);
        var adjusted = LyricOffsetCalculator.Apply(rawPosition, store.Get("Neon Horizon", "Midnight Drive"));

        Assert.Equal(0, ActiveLineSelector.SelectIndex(lines, rawPosition));
        Assert.Equal(1, ActiveLineSelector.SelectIndex(lines, adjusted));
    }
}
