using CreigPlay.Playback.Engine.Sources;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class PlaybackSourceRegistryTests
{
    [Fact]
    public void RegisterAndFind_LocatesRegisteredSources()
    {
        var registry = new PlaybackSourceRegistry();
        Assert.NotEmpty(registry.All);
        Assert.NotNull(registry.Find("spotify"));
    }
}
