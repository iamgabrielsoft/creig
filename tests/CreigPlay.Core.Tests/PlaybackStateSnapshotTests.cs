using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class PlaybackStateSnapshotTests
{
    [Fact]
    public void HasActiveTrack_RequiresNamedTrack()
    {
        var progress = new PlaybackProgress(TimeSpan.Zero, TimeSpan.FromSeconds(180), true, DateTimeOffset.UtcNow);
        var active = new PlaybackStateSnapshot(
            new TrackMetadata(new TrackId("1"), "Song", "Artist", TimeSpan.FromSeconds(180)),
            progress,
            "Spotify");
        var idle = new PlaybackStateSnapshot(null, progress, "Spotify");

        Assert.True(active.HasActiveTrack);
        Assert.False(idle.HasActiveTrack);
    }
}
