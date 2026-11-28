using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyTokenRequestTests
{
    [Fact]
    public void ToFormFields_ContainsGrantTypeAndClientId()
    {
        var request = new SpotifyTokenRequest("authorization_code", "client-1", "code-1", "http://127.0.0.1:43821/callback", "verifier-1", null);
        var fields = request.ToFormFields();

        Assert.Equal("authorization_code", fields["grant_type"]);
        Assert.Equal("client-1", fields["client_id"]);
        Assert.Equal("code-1", fields["code"]);
        Assert.Equal("verifier-1", fields["code_verifier"]);
    }
}
