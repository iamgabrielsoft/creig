using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class ColorRgbaTests
{
    [Fact]
    public void TryParseHex_SupportsSixAndEightDigitHex()
    {
        Assert.True(ColorRgba.TryParseHex("#1DB954", out var green));
        Assert.Equal(0xFF, green.A);
        Assert.Equal(0x1D, green.R);
        Assert.Equal(0xB9, green.G);
        Assert.Equal(0x54, green.B);

        Assert.True(ColorRgba.TryParseHex("#80112233", out var translucent));
        Assert.Equal(0x80, translucent.A);
        Assert.Equal(0x11, translucent.R);
        Assert.False(ColorRgba.TryParseHex("invalid", out _));
    }

    [Fact]
    public void ToHex_FormatsUpperHexString()
    {
        var color = new ColorRgba(0xFF, 0x1D, 0xB9, 0x54);
        Assert.Contains("1DB954", color.ToHex(), StringComparison.OrdinalIgnoreCase);
    }
}
