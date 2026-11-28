using CreigPlay.Core.Models;
using CreigPlay.Presentation.Rendering;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class OverlayPositionCalculatorTests
{
    [Fact]
    public void ComputeAndClamp_KeepsOverlayWithinMonitorBounds()
    {
        var screen = new OverlayAnchorRect(0, 0, 1920, 1080);
        var size = new OverlayDimensions(800, 120);

        var bottom = OverlayPositionCalculator.Compute("Bottom", screen, size);
        Assert.True(bottom.Left > 0);
        Assert.True(bottom.Top > 800);

        var clamped = OverlayPositionCalculator.ClampInside(new OverlayCoordinates(-500, 5000), screen, size);
        Assert.True(clamped.Left >= 0);
        Assert.True(clamped.Top <= screen.ScreenHeight - size.Height);
    }
}
