using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class JsonSettingsRepositoryTests
{
    [Fact]
    public void SaveAndLoad_RoundTripsSettingsSnapshot()
    {
        var fs = new InMemoryFileSystem();
        var repo = new JsonSettingsRepository("/cfg/settings.json", fs);
        var modified = SettingsDefaults.Create() with { FontSize = 40, TextColor = "#FF1DB954" };

        repo.Save(modified);
        var loaded = repo.Load();

        Assert.Equal(40, loaded.FontSize);
        Assert.Equal("#FF1DB954", loaded.TextColor);
    }
}
