using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Demo;
using CreigPlay.Playback.Engine.Timeline;
using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class DemoPlaybackEndToEndTests
{
    [Fact]
    public void DemoSession_ProducesActiveLyricCuesOverTime()
    {
        var session = new DemoPlaybackSession();
        var track = session.CurrentTrack;
        var lines = track.Cues.Select(cue => new LyricLine(cue.At, cue.Text)).ToList();
        var doc = new LyricDocument(LyricFormat.Lrc, lines);

        session.Advance(TimeSpan.FromSeconds(6));
        var idx = ActiveLineSelector.SelectIndex(doc.Lines, session.State.Position);
        var active = idx >= 0 ? doc.Lines[idx] : null;
        var next = NextLineSelector.Select(doc.Lines, idx);
        var model = LyricRenderModelMapper.Map(active, next, session.State.Position, showNextLine: true, showTranslation: false, primaryFontSize: 32);

        Assert.True(idx >= 0);
        Assert.False(string.IsNullOrWhiteSpace(model.PrimaryText));
    }
}
