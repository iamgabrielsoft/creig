using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class DurationPenaltyCalculatorTests
{
    [Fact]
    public void ComputeDelta_RewardsExactDurationAndPenalizesLargeMismatch()
    {
        var exact = DurationPenaltyCalculator.ComputeDelta(200, TimeSpan.FromSeconds(200));
        var far = DurationPenaltyCalculator.ComputeDelta(260, TimeSpan.FromSeconds(200));

        Assert.True(exact > far);
    }
}
