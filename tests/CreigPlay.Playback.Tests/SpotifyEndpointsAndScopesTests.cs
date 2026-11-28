using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyEndpointsAndScopesTests
{
    [Fact]
    public void EndpointsAndScopes_AreConfiguredCorrectly()
    {
        Assert.StartsWith("https://accounts.spotify.com", SpotifyEndpoints.AuthorizeUrl, StringComparison.Ordinal);
        Assert.StartsWith("https://api.spotify.com", SpotifyEndpoints.CurrentlyPlayingUrl, StringComparison.Ordinal);
        Assert.Contains(SpotifyScopes.ReadCurrentlyPlaying, SpotifyScopes.DefaultScopeString, StringComparison.Ordinal);
    }
}
