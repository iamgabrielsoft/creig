using CreigPlay.Storage.Core.Presets;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class PresetCatalogTests
{
    [Fact]
    public void ColorAndFontCatalogs_ProvideDefaultPresets()
    {
        Assert.NotEmpty(ColorPresetCatalog.DefaultPresets);
        Assert.NotEmpty(FontPresetCatalog.DefaultPresets);
        Assert.All(ColorPresetCatalog.DefaultPresets, p => Assert.StartsWith("#", p.HexValue));
    }
}
