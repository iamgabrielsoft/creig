using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class AudioSessionInfoTests
{
    [Fact]
    public void PreservesSessionIdentity()
    {
        var now = DateTimeOffset.UtcNow;
        var session = new AudioSessionInfo("MSEdge", "YouTube Music", true, now);

        Assert.Equal("MSEdge", session.AppUserModelId);
        Assert.Equal("YouTube Music", session.DisplayName);
        Assert.True(session.IsPlaying);
    }
}
