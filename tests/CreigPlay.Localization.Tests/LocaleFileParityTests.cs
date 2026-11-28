using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocaleFileParityTests
{
    [Fact]
    public void LoadFromFile_ReturnsEmptyForMissingPath()
    {
        var loader = new LocaleResourceLoader();
        var missing = loader.LoadFromFile("/nonexistent/path/locale.json");
        Assert.Empty(missing);
    }
}
