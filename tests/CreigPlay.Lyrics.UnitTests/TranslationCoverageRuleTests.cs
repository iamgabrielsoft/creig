using CreigPlay.Lyrics.Translations;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TranslationCoverageRuleTests
{
    [Fact]
    public void IsSatisfied_EnforcesMinimumCoverageRatio()
    {
        var rule = TranslationCoverageRule.Default;
        Assert.True(rule.IsSatisfied(alignedLines: 8, sungLines: 10, translatedLines: 10));
        Assert.False(rule.IsSatisfied(alignedLines: 1, sungLines: 10, translatedLines: 10));
    }
}
