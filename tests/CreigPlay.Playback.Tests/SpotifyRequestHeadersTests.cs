using CreigPlay.Playback.Engine.Spotify.Api;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyRequestHeadersTests
{
    [Fact]
    public void ApplyBearerToken_SetsAuthorizationHeader()
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.spotify.com/v1/me/player");
        SpotifyRequestHeaders.ApplyBearerToken(req, "access-xyz");

        Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
        Assert.Equal("access-xyz", req.Headers.Authorization?.Parameter);
    }
}
