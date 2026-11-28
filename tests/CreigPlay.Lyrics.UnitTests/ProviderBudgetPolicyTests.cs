using CreigPlay.Lyrics.Providers;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class ProviderBudgetPolicyTests
{
    [Fact]
    public void GetTimeout_ReturnsConfiguredTimeoutsPerProvider()
    {
        var policy = new ProviderBudgetPolicy();
        Assert.True(policy.GetTimeout("lrclib") > TimeSpan.Zero);
        Assert.True(policy.GetTimeout("netease") > TimeSpan.Zero);
        Assert.True(policy.GetTimeout("kugou") > TimeSpan.Zero);
    }
}
