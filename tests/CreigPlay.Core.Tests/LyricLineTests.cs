using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class LyricLineTests
{
    [Fact]
    public void FlagsReflectWordsAndTranslation()
    {
        var line = new LyricLine(TimeSpan.FromSeconds(1), "Hello world")
        {
            End = TimeSpan.FromSeconds(4),
            Translation = "Hola mundo",
            Words = [new LyricWord(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), "Hello")]
        };

        Assert.True(line.HasWords);
        Assert.True(line.HasTranslation);
        Assert.False(line.IsPlainText);
    }
}
