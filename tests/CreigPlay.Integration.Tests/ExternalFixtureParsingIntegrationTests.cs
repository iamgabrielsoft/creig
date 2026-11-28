using CreigPlay.Lyrics.Parsers;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class ExternalFixtureParsingIntegrationTests
{
    [Fact]
    public void FixtureFiles_ParseCleanlyAcrossLrcTtmlSrtAndWebVtt()
    {
        var root = FindRepoRoot();
        var parser = new CompositeLyricParser();

        var lrc = parser.Parse(File.ReadAllText(Path.Combine(root, "tests", "Fixtures", "Lyrics", "Lrc", "enhanced-karaoke.lrc")));
        var ttml = parser.Parse(File.ReadAllText(Path.Combine(root, "tests", "Fixtures", "Lyrics", "Ttml", "word-karaoke.ttml")));
        var srt = parser.Parse(File.ReadAllText(Path.Combine(root, "tests", "Fixtures", "Lyrics", "Srt", "standard.srt")));
        var vtt = parser.Parse(File.ReadAllText(Path.Combine(root, "tests", "Fixtures", "Lyrics", "WebVtt", "standard.vtt")));

        Assert.True(lrc.Lines.Count >= 3);
        Assert.True(ttml.Lines.Count >= 2);
        Assert.Equal(3, srt.Lines.Count);
        Assert.Equal(2, vtt.Lines.Count);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "CreigPlay.sln")))
                return dir.FullName;
            dir = dir.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
