using CreigPlay.Core.Models;
using CreigPlay.Playback.Engine.Commands;
using Xunit;

namespace CreigPlay.Playback.Tests;

public sealed class CommandDispatchPolicyTests
{
    [Fact]
    public void CanDispatch_ChecksPlaybackCapabilities()
    {
        var caps = new PlaybackCapabilities(true, true, false, false, false);

        Assert.True(CommandDispatchPolicy.CanDispatch("TogglePlayback", caps));
        Assert.True(CommandDispatchPolicy.CanDispatch("NextTrack", caps));
        Assert.False(CommandDispatchPolicy.CanDispatch("PreviousTrack", caps));
        Assert.False(CommandDispatchPolicy.CanDispatch("Seek", caps));
    }
}
