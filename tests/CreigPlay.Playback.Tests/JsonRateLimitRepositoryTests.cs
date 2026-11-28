using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Spotify.Storage;
using CreigPlay.Storage.Core.Serialization;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class JsonRateLimitRepositoryTests
{
    [Fact]
    public void SaveLoadAndClear_RoundTripsRateLimitWindow()
    {
        var fs = new InMemoryFileSystem();
        var repo = new JsonRateLimitRepository("/app/ratelimit.json", fs);
        var window = new RateLimitWindow(new DateTimeOffset(2026, 6, 1, 13, 0, 0, TimeSpan.Zero), "429");

        repo.Save(window);
        var loaded = repo.Load();

        Assert.NotNull(loaded);
        Assert.Equal(window.RetryAfterUtc, loaded!.RetryAfterUtc);

        repo.Clear();
        Assert.Null(repo.Load());
    }
}
