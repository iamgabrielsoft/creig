using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyAuthUrlBuilderTests
{
    [Fact]
    public void Build_IncludesClientIdStateAndChallenge()
    {
        var pkce = PkceGenerator.Create();
        var url = SpotifyAuthUrlBuilder.Build("client-123", pkce, "state-xyz");

        Assert.Contains("client_id=client-123", url, StringComparison.Ordinal);
        Assert.Contains("state=state-xyz", url, StringComparison.Ordinal);
        Assert.Contains("code_challenge_method=S256", url, StringComparison.Ordinal);
    }
}
