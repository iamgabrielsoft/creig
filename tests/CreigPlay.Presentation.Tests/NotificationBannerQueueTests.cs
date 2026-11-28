using CreigPlay.Presentation.State;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class NotificationBannerQueueTests
{
    [Fact]
    public void ShowAndDismiss_UpdatesAndClearsActiveBanner()
    {
        var queue = new NotificationBannerQueue();
        queue.ShowInfo("Ready", "Connected");
        Assert.Equal("Ready", queue.Active?.Title);
        Assert.False(queue.Active!.IsError);

        queue.ShowError("Warning", "Rate limited");
        Assert.Equal("Warning", queue.Active?.Title);
        Assert.True(queue.Active!.IsError);

        queue.Dismiss();
        Assert.Null(queue.Active);
    }
}
