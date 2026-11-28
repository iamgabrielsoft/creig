using CreigPlay.Playback.Engine.Spotify.Auth;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyCallbackParserTests
{
    [Fact]
    public void Parse_ValidatesStateAndExtractsCode()
    {
        var uri = new Uri("http://127.0.0.1:43821/callback?code=abc123&state=expected-state");
        var result = SpotifyCallbackParser.Parse(uri, "expected-state");

        Assert.True(result.Succeeded);
        Assert.Equal("abc123", result.Code);
    }

    [Fact]
    public void Parse_RejectsMismatchedState()
    {
        var uri = new Uri("http://127.0.0.1:43821/callback?code=abc123&state=wrong");
        var result = SpotifyCallbackParser.Parse(uri, "expected-state");

        Assert.False(result.Succeeded);
    }
}
