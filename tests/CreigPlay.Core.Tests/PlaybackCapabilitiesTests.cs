using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class PlaybackCapabilitiesTests
{
    [Fact]
    public void StoresCapabilityFlags()
    {
        var caps = new PlaybackCapabilities(true, true, false, true, true);
        Assert.True(caps.CanPlayPause);
        Assert.True(caps.CanSkipNext);
        Assert.False(caps.CanSkipPrevious);
        Assert.True(caps.CanSeek);
        Assert.True(caps.RequiresAuthorization);
    }
}
