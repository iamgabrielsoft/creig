using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsClamperTests
{
    [Fact]
    public void Clamp_EnforcesFontSizeAndOpacityBounds()
    {
        var invalid = SettingsDefaults.Create() with { FontSize = 999, Opacity = -5.0 };
        var clamped = SettingsClamper.Clamp(invalid);

        Assert.Equal(SettingsDefaults.MaxFontSize, clamped.FontSize);
        Assert.Equal(SettingsDefaults.MinOpacity, clamped.Opacity);
    }
}
