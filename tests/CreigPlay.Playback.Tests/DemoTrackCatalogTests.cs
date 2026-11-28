using CreigPlay.Playback.Engine.Demo;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class DemoTrackCatalogTests
{
    [Fact]
    public void DefaultTracks_ProvidesTracksWithLyrics()
    {
        Assert.NotEmpty(DemoTrackCatalog.DefaultTracks);
        Assert.All(DemoTrackCatalog.DefaultTracks, track => Assert.NotEmpty(track.Cues));
    }
}
