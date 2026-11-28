using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class OverlayDimensionsTests
{
    [Fact]
    public void ClampWidth_EnforcesBounds()
    {
        var tooSmall = new OverlayDimensions(100, 80).ClampWidth();
        var tooLarge = new OverlayDimensions(5000, 80).ClampWidth();

        Assert.Equal(OverlayDimensions.MinWidth, tooSmall.Width);
        Assert.Equal(OverlayDimensions.MaxWidth, tooLarge.Width);
    }
}
