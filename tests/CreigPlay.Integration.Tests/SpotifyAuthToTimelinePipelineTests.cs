using CreigPlay.Core.Enums;
using CreigPlay.Playback.Engine.Sources;
using CreigPlay.Playback.Engine.Spotify.Api;
using CreigPlay.Playback.Engine.Spotify.Auth;
using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class SpotifyAuthToTimelinePipelineTests
{
    [Fact]
    public void AuthUrlCallbackApiParseAndTimelineEstimation_WorkEndToEnd()
    {
        var pkce = PkceGenerator.Create();
        var state = PkceGenerator.CreateStateToken();
        var authUrl = SpotifyAuthUrlBuilder.Build("client-id-123", pkce, state);
        Assert.Contains(state, authUrl, StringComparison.Ordinal);

        var callback = SpotifyCallbackParser.Parse(new Uri($"http://127.0.0.1:43821/callback?code=auth-code&state={state}"), state);
        Assert.True(callback.Succeeded);

        var sampledAt = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var json = """
        {
          "timestamp": 1730000000000,
          "progress_ms": 30000,
          "is_playing": true,
          "currently_playing_type": "track",
          "item": {
            "id": "track-99",
            "name": "Midnight Drive",
            "duration_ms": 200000,
            "artists": [{ "id": "art-1", "name": "Neon Horizon" }]
          }
        }
        """;

        var snapshot = SpotifyApiResponseParser.ParseCurrentlyPlaying(json, sampledAt);
        Assert.NotNull(snapshot);

        var estimator = new LinearTimelineEstimator();
        var estimated = estimator.EstimatePosition(snapshot!.Progress, sampledAt.AddSeconds(4));
        Assert.Equal(TimeSpan.FromSeconds(34), estimated);

        var sm = new PlaybackStateMachine();
        sm.TransitionTo(MediaConnectionState.Connected, "polled");
        Assert.Equal(MediaConnectionState.Connected, sm.Current);
    }
}
