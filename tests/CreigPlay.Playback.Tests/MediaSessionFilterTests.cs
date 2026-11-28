using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Sources;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class MediaSessionFilterTests
{
    [Fact]
    public void SelectBestYouTubeMusicSession_PrefersPlayingBrowserSession()
    {
        var now = DateTimeOffset.UtcNow;
        var filter = new MediaSessionFilter();
        var sessions = new[]
        {
            new AudioSessionInfo("Spotify.exe", "Spotify", true, now),
            new AudioSessionInfo("Chrome", "YouTube Music", true, now)
        };

        var selected = filter.SelectBestYouTubeMusicSession(sessions);
        Assert.NotNull(selected);
        Assert.Equal("Chrome", selected!.AppUserModelId);
    }
}
