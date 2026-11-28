using CreigPlay.Core.Enums;
using CreigPlay.Presentation.Theming;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class ThemeResourceResolverTests
{
    [Fact]
    public void ResolveDictionaryUri_ReturnsXamlPathPerTheme()
    {
        var resolver = new ThemeResourceResolver();
        var uri = resolver.ResolveDictionaryUri(ThemePreset.Spotify);

        Assert.EndsWith(".xaml", uri, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Spotify", uri, StringComparison.OrdinalIgnoreCase);
    }
}
