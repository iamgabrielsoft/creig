using CreigPlay.Core.Enums;
using CreigPlay.Playback.Engine.Sources;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class PlaybackStateMachineTests
{
    [Fact]
    public void TransitionTo_UpdatesCurrentStateAndAppendsHistory()
    {
        var sm = new PlaybackStateMachine();
        var t1 = sm.TransitionTo(MediaConnectionState.Connecting, "startup");
        var t2 = sm.TransitionTo(MediaConnectionState.Connected, "token-ready");

        Assert.Equal(MediaConnectionState.Connected, sm.Current);
        Assert.Equal(2, sm.History.Count);
        Assert.Equal("startup", t1.Reason);
        Assert.Equal("token-ready", t2.Reason);
    }
}
