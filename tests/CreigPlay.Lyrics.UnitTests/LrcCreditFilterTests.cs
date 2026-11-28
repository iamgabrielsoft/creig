using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrcCreditFilterTests
{
    [Fact]
    public void IsCreditLine_DetectsAttributionHeaders()
    {
        Assert.True(LrcCreditFilter.IsCreditLine("Lyrics by: Jane Doe"));
        Assert.True(LrcCreditFilter.IsCreditLine("Composed by: John Smith"));
        Assert.False(LrcCreditFilter.IsCreditLine("Streetlights blur across the glass"));
    }
}
