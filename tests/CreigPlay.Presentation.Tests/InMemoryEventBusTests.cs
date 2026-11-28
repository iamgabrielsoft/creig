using CreigPlay.Presentation.Events;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class InMemoryEventBusTests
{
    [Fact]
    public void PublishAndUnsubscribe_DeliversToActiveSubscribersOnly()
    {
        var bus = new InMemoryEventBus();
        var received = new List<string>();

        var sub = bus.Subscribe<LyricsRefreshRequestedEvent>(evt => received.Add(evt.Reason));
        bus.Publish(new LyricsRefreshRequestedEvent("manual"));

        sub.Dispose();
        bus.Publish(new LyricsRefreshRequestedEvent("ignored"));

        Assert.Single(received);
        Assert.Equal("manual", received[0]);
    }
}
