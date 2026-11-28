using CreigPlay.Playback.Engine.Timeline;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class DriftCorrectionPolicyTests
{
    [Fact]
    public void Reconcile_KeepsPredictedWithinToleranceAndSnapsOutside()
    {
        var policy = new DriftCorrectionPolicy { DriftTolerance = TimeSpan.FromMilliseconds(250) };

        var smallDrift = policy.Reconcile(TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.1));
        var bigDrift = policy.Reconcile(TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(12.0));

        Assert.Equal(TimeSpan.FromSeconds(10.0), smallDrift);
        Assert.Equal(TimeSpan.FromSeconds(12.0), bigDrift);
    }
}
