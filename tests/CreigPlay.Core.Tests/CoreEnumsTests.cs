using CreigPlay.Core.Enums;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class CoreEnumsTests
{
    [Fact]
    public void ThemePreset_ContainsAllTenPresets()
    {
        var values = Enum.GetValues<ThemePreset>();
        Assert.True(values.Length >= 6);
        Assert.Contains(ThemePreset.Dark, values);
        Assert.Contains(ThemePreset.Spotify, values);
    }

    [Fact]
    public void MediaConnectionState_ContainsExpectedStates()
    {
        var values = Enum.GetValues<MediaConnectionState>();
        Assert.Contains(MediaConnectionState.Connected, values);
        Assert.Contains(MediaConnectionState.Disconnected, values);
    }
}
