using CreigPlay.Playback.Engine.Spotify.Api;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class SpotifyApiResponseParserTests
{
    [Fact]
    public void ParseCurrentlyPlaying_ExtractsTrackAndProgress()
    {
        var json = """
        {
          "timestamp": 1730000000000,
          "progress_ms": 42000,
          "is_playing": true,
          "currently_playing_type": "track",
          "item": {
            "id": "t1",
            "name": "Midnight Drive",
            "duration_ms": 214000,
            "album": { "id": "a1", "name": "City Lights" },
            "artists": [{ "id": "ar1", "name": "Neon Horizon" }]
          }
        }
        """;

        var snapshot = SpotifyApiResponseParser.ParseCurrentlyPlaying(json, DateTimeOffset.UtcNow);
        Assert.NotNull(snapshot);
        Assert.True(snapshot!.HasActiveTrack);
        Assert.Equal("Midnight Drive", snapshot.Track!.Title);
        Assert.Equal("Neon Horizon", snapshot.Track.Artist);
        Assert.Equal(TimeSpan.FromSeconds(42), snapshot.Progress.Position);
    }
}
