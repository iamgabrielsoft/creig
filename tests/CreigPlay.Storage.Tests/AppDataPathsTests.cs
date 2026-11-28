using CreigPlay.Storage.Core.Paths;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class AppDataPathsTests
{
    [Fact]
    public void CustomRoot_DerivesExpectedChildPaths()
    {
        var paths = new AppDataPaths("/custom/appdata");
        Assert.Equal("/custom/appdata", paths.RootDirectory);
        Assert.Contains("settings", paths.SettingsFile, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("lyrics", paths.LyricsCacheDirectory, StringComparison.OrdinalIgnoreCase);
    }
}
