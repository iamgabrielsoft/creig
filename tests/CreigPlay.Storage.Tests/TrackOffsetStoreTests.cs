using CreigPlay.Storage.Core.Offsets;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class TrackOffsetStoreTests
{
    [Fact]
    public void SetAndGet_PersistsAndResetsTrackOffsets()
    {
        var store = new TrackOffsetStore();
        Assert.Equal(0.0, store.Get("Neon Horizon", "Midnight Drive"));

        store.Set("Neon Horizon", "Midnight Drive", 1.25);
        Assert.Equal(1.25, store.Get("Neon Horizon", "Midnight Drive"), 4);

        store.Set("Neon Horizon", "Midnight Drive", 0.0);
        Assert.Equal(0.0, store.Get("Neon Horizon", "Midnight Drive"));
    }
}
