using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Parsers;
using CreigPlay.Playback.Engine.Timeline;
using CreigPlay.Presentation.Mappers;
using CreigPlay.Presentation.Rendering;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class LyricsToRenderPipelineTests
{
    [Fact]
    public void EnhancedLrc_ParsesSelectsActiveLineAndMapsRenderModel()
    {
        var lrc = "[00:01.00]<00:01.00>We <00:01.50>chase <00:02.00>the <00:02.50>glow\n[00:05.00]<00:05.00>Through <00:05.80>quiet <00:06.50>streets";
        var parser = new CompositeLyricParser();
        var doc = parser.Parse(lrc);

        Assert.Equal(LyricQuality.WordSynced, doc.Quality);

        var position = TimeSpan.FromSeconds(2.0);
        var activeIdx = ActiveLineSelector.SelectIndex(doc.Lines, position);
        Assert.Equal(0, activeIdx);

        var active = doc.Lines[activeIdx];
        var next = NextLineSelector.Select(doc.Lines, activeIdx);
        var model = LyricRenderModelMapper.Map(active, next, position, showNextLine: true, showTranslation: false, primaryFontSize: 34);

        Assert.Contains("chase", model.PrimaryText, StringComparison.Ordinal);
        Assert.Contains("quiet", model.SecondaryText, StringComparison.Ordinal);
        Assert.True(SweepLayoutBuilder.AggregateProgress(model.Segments) > 0.0);
    }
}
