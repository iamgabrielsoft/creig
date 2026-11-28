using CreigPlay.Playback.Engine.Demo;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class DemoPlaybackSessionTests
{
    [Fact]
    public void AdvanceToggleAndSkip_UpdatesDemoSessionState()
    {
        var session = new DemoPlaybackSession();
        var initial = session.CurrentTrack;

        session.Advance(TimeSpan.FromSeconds(5));
        Assert.True(session.State.Position >= TimeSpan.FromSeconds(5));

        session.TogglePlayback();
        Assert.False(session.State.IsPlaying);

        session.NextTrack();
        session.PreviousTrack();
        Assert.Equal(initial.Title, session.CurrentTrack.Title);
    }
}
