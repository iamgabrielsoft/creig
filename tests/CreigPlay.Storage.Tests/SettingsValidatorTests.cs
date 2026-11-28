using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsValidatorTests
{
    [Fact]
    public void Validate_ReportsErrorsForOutOfRangeValues()
    {
        var bad = SettingsDefaults.Create() with { FontSize = 2, Opacity = 4.0, TextColor = "not-a-color" };
        var result = SettingsValidator.Validate(bad);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 2);
    }
}
