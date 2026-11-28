using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class PkceGeneratorTests
{
    [Fact]
    public void Create_ProducesValidBase64UrlVerifierAndChallenge()
    {
        var pair = PkceGenerator.Create();
        Assert.True(pair.CodeVerifier.Length >= 43);
        Assert.DoesNotContain("+", pair.CodeChallenge);
        Assert.DoesNotContain("/", pair.CodeChallenge);
        Assert.DoesNotContain("=", pair.CodeChallenge);
        Assert.Equal("S256", pair.Method);
    }
}
