using CreigPlay.Playback.Engine.Spotify.Polling;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class ExponentialBackoffPolicyTests
{
    [Fact]
    public void ComputeDelay_GrowsExponentiallyAndCapsAtMax()
    {
        var policy = new ExponentialBackoffPolicy
        {
            InitialDelay = TimeSpan.FromSeconds(1),
            MaxDelay = TimeSpan.FromSeconds(10)
        };

        var d1 = policy.ComputeDelay(1);
        var d2 = policy.ComputeDelay(2);
        var d10 = policy.ComputeDelay(10);

        Assert.True(d2 >= d1);
        Assert.True(d10 <= policy.MaxDelay);
    }
}
