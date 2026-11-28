using CreigPlay.Lyrics.Parsers.Lrc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LrcOffsetTagTests
{
    [Fact]
    public void Parse_ExtractsPositiveAndNegativeOffsets()
    {
        var offset = LrcOffsetTag.Parse(["[ti:Demo]", "[offset:500]", "[00:01.00]Hello"]);
        Assert.Equal(TimeSpan.FromMilliseconds(500), offset);

        var none = LrcOffsetTag.Parse(["[00:01.00]Hello"]);
        Assert.Equal(TimeSpan.Zero, none);
    }
}
