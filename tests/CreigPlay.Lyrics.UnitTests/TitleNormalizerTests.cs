using CreigPlay.Lyrics.Matching;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TitleNormalizerTests
{
    [Fact]
    public void Normalize_RemovesPunctuationAndLowercases()
    {
        var normalized = TitleNormalizer.Normalize("Midnight Drive - Live!");
        Assert.Equal("midnightdrivelive", normalized);
    }
}
