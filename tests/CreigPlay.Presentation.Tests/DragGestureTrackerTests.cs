using CreigPlay.Presentation.State;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class DragGestureTrackerTests
{
    [Fact]
    public void PointerMove_StartsDragOnlyAfterThreshold()
    {
        var tracker = new DragGestureTracker();
        tracker.PointerDown(100, 100);

        Assert.False(tracker.PointerMove(101, 101));
        Assert.True(tracker.PointerMove(130, 130));
        Assert.False(tracker.PointerUp());

        tracker.PointerDown(100, 100);
        Assert.True(tracker.PointerUp());
    }
}
