using CreigPlay.Presentation.Commands;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class AsyncRelayCommandTests
{
    [Fact]
    public async Task ExecuteAsync_RunsDelegateAndClearsExecutingFlag()
    {
        var ran = false;
        var command = new AsyncRelayCommand(async _ =>
        {
            await Task.Yield();
            ran = true;
        });

        await command.ExecuteAsync();
        Assert.True(ran);
        Assert.False(command.IsExecuting);
    }
}
