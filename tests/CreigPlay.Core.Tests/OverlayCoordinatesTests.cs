using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class OverlayCoordinatesTests
{
    [Fact]
    public void IsFinite_RejectsNaNAndInfinity()
    {
        Assert.True(new OverlayCoordinates(100, 200).IsFinite);
        Assert.False(new OverlayCoordinates(double.NaN, 200).IsFinite);
        Assert.False(new OverlayCoordinates(100, double.PositiveInfinity).IsFinite);
    }
}
