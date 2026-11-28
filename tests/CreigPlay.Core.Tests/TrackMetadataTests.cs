using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class TrackMetadataTests
{
    [Fact]
    public void HasIdentity_RequiresNonEmptyTitle()
    {
        var valid = new TrackMetadata(new TrackId("1"), "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(210));
        var empty = new TrackMetadata(new TrackId("2"), "", "Neon Horizon", TimeSpan.FromSeconds(210));

        Assert.True(valid.HasIdentity);
        Assert.False(empty.HasIdentity);
    }

    [Fact]
    public void CacheKeyText_NormalizesCaseAndDuration()
    {
        var track = new TrackMetadata(new TrackId("1"), "  Midnight Drive ", " neon horizon ", TimeSpan.FromSeconds(214.4));
        Assert.Equal("NEON HORIZON\nMIDNIGHT DRIVE\n214", track.CacheKeyText);
    }
}
