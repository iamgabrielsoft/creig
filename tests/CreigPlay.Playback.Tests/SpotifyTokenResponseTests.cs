using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyTokenResponseTests
{
    [Fact]
    public void ToSnapshot_ConvertsResponseToAuthTokenSnapshot()
    {
        var response = new SpotifyTokenResponse
        {
            AccessToken = "token-1",
            RefreshToken = "refresh-1",
            ExpiresInSeconds = 3600,
            Scope = SpotifyScopes.DefaultScopeString
        };

        var issued = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var snapshot = response.ToSnapshot(issued);

        Assert.NotNull(snapshot);
        Assert.Equal("token-1", snapshot!.AccessToken);
        Assert.Equal(issued.AddSeconds(3600), snapshot.ExpiresAtUtc);
    }
}
