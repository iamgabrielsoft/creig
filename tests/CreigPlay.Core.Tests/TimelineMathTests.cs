using CreigPlay.Core.Time;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class TimelineMathTests
{
    [Fact]
    public void ClampMinMaxAndLerp_ReturnExpectedValues()
    {
        var clamped = TimelineMath.Clamp(TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(0), TimeSpan.FromSeconds(10));
        Assert.Equal(TimeSpan.FromSeconds(10), clamped);
        Assert.Equal(TimeSpan.FromSeconds(8), TimelineMath.Max(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(8)));
        Assert.Equal(TimeSpan.FromSeconds(3), TimelineMath.Min(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(8)));
        Assert.Equal(15.0, TimelineMath.Lerp(10.0, 20.0, 0.5), 4);
    }
}
