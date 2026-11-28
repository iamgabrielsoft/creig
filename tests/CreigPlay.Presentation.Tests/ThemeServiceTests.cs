using CreigPlay.Core.Enums;
using CreigPlay.Presentation.Theming;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class ThemeServiceTests
{
    [Fact]
    public void Apply_UpdatesCurrentPaletteAndRaisesEvent()
    {
        var service = new ThemeService();
        ThemePalette? received = null;
        service.ThemeChanged += palette => received = palette;

        service.Apply(ThemePreset.Spotify);

        Assert.Equal(ThemePreset.Spotify, service.CurrentPreset);
        Assert.NotNull(received);
        Assert.NotEmpty(ThemePaletteCatalog.All);
    }
}
