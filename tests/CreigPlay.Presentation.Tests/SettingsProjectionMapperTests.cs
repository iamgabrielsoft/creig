using CreigPlay.Presentation.Mappers;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class SettingsProjectionMapperTests
{
    [Fact]
    public void ExtractDimensions_ReflectsOverlayWidth()
    {
        var settings = SettingsDefaults.Create() with { OverlayWidth = 860 };
        var dims = SettingsProjectionMapper.ExtractDimensions(settings);

        Assert.Equal(860, dims.Width);
    }
}
