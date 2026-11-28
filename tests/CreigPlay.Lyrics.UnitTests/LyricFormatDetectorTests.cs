using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class LyricFormatDetectorTests
{
    [Fact]
    public void Detect_IdentifiesSupportedFormats()
    {
        Assert.Equal(LyricFormat.Ttml, LyricFormatDetector.Detect("<tt><body><p/></body></tt>"));
        Assert.Equal(LyricFormat.WebVtt, LyricFormatDetector.Detect("WEBVTT\n\n00:00:01.000 --> 00:00:02.000\nHi"));
        Assert.Equal(LyricFormat.Srt, LyricFormatDetector.Detect("1\n00:00:01,000 --> 00:00:02,000\nHi"));
        Assert.Equal(LyricFormat.EnhancedLrc, LyricFormatDetector.Detect("[00:01.00]<00:01.00>Hi"));
        Assert.Equal(LyricFormat.Lrc, LyricFormatDetector.Detect("[00:01.00]Hi"));
    }
}
