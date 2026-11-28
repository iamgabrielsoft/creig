using CreigPlay.Presentation.Base;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class ImmediateUiDispatcherTests
{
    [Fact]
    public async Task InvokeAndInvokeAsync_RunActionsSynchronously()
    {
        var count = 0;
        Assert.True(ImmediateUiDispatcher.Instance.CheckAccess());

        ImmediateUiDispatcher.Instance.Invoke(() => count++);
        await ImmediateUiDispatcher.Instance.InvokeAsync(() => count++);

        Assert.Equal(2, count);
    }
}
