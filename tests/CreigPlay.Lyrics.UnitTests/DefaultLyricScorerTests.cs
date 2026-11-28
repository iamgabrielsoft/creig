using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class DefaultLyricScorerTests
{
    [Fact]
    public void Score_RanksExactMatchAboveMismatchedCandidate()
    {
        var scorer = new DefaultLyricScorer();

        var strong = scorer.Score("Midnight Drive", "Neon Horizon", 214.0, "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        var weak = scorer.Score("Different Song", "Other Band", 310.0, "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));

        Assert.True(strong >= scorer.MinimumScore);
        Assert.True(strong > weak);
    }
}
