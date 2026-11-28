using CreigPlay.Presentation.Rendering;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class GlowStyleMetricsTests
{
    [Fact]
    public void DefaultAndDisabled_ExposeDistinctBlurRadii()
    {
        Assert.True(GlowStyleMetrics.Default.Enabled);
        Assert.True(GlowStyleMetrics.Default.BlurRadius > 0);
        Assert.False(GlowStyleMetrics.Disabled.Enabled);
        Assert.Equal(0.0, GlowStyleMetrics.Disabled.BlurRadius);
    }
}
