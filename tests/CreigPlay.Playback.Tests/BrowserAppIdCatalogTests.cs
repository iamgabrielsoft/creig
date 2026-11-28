using CreigPlay.Playback.Engine.Sources;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class BrowserAppIdCatalogTests
{
    [Fact]
    public void IsSupportedBrowser_MatchesChromeEdgeAndFirefoxIds()
    {
        Assert.True(BrowserAppIdCatalog.IsSupportedBrowser("Chrome"));
        Assert.True(BrowserAppIdCatalog.IsSupportedBrowser("MSEdge"));
        Assert.False(BrowserAppIdCatalog.IsSupportedBrowser("Notepad.exe"));
    }
}
