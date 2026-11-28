using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsDefaultsTests
{
    [Fact]
    public void Create_ProducesValidDefaultSnapshot()
    {
        var defaults = SettingsDefaults.Create();
        var validation = SettingsValidator.Validate(defaults);

        Assert.True(validation.IsValid);
        Assert.NotEmpty(defaults.LyricsSources);
    }
}
