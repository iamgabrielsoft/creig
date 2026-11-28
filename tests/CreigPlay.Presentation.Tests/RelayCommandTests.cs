using CreigPlay.Presentation.Commands;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class RelayCommandTests
{
    [Fact]
    public void CanExecuteAndExecute_WorkAsExpected()
    {
        var allowed = false;
        var executed = 0;
        var command = new RelayCommand(() => executed++, () => allowed);

        Assert.False(command.CanExecute(null));

        allowed = true;
        Assert.True(command.CanExecute(null));
        command.Execute(null);
        Assert.Equal(1, executed);
    }
}
