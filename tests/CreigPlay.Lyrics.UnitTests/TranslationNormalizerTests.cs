using CreigPlay.Lyrics.Translations;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class TranslationNormalizerTests
{
    [Fact]
    public void Normalize_DropsDuplicateOfOriginalLine()
    {
        Assert.Null(TranslationNormalizer.Normalize("Same line", "Same line"));
        Assert.Equal("Translated line", TranslationNormalizer.Normalize("  Translated line  ", "Original line"));
    }
}
