using CreigPlay.Storage.Core.Offsets;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class TrackOffsetKeyTests
{
    [Fact]
    public void Build_IsCaseInsensitiveAndTrimmed()
    {
        var k1 = TrackOffsetKey.Build(" Neon Horizon ", "Midnight Drive");
        var k2 = TrackOffsetKey.Build("neon horizon", "  midnight drive ");
        Assert.Equal(k1, k2);
    }
}
