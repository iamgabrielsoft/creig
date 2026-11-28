using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Spotify.Storage;
using CreigPlay.Storage.Core.Serialization;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class JsonSessionRepositoryTests
{
    [Fact]
    public void SaveLoadAndClear_RoundTripsTokenSnapshot()
    {
        var fs = new InMemoryFileSystem();
        var repo = new JsonSessionRepository("/app/session.json", fs);
        var token = new AuthTokenSnapshot("acc", "ref", new DateTimeOffset(2026, 6, 1, 13, 0, 0, TimeSpan.Zero), "scope");

        repo.Save(token);
        var loaded = repo.Load();

        Assert.NotNull(loaded);
        Assert.Equal("acc", loaded!.AccessToken);
        Assert.Equal("ref", loaded.RefreshToken);

        repo.Clear();
        Assert.Null(repo.Load());
    }
}
