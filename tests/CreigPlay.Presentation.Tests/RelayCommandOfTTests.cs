using CreigPlay.Presentation.Commands;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class RelayCommandOfTTests
{
    [Fact]
    public void Execute_PassesTypedParameter()
    {
        string? received = null;
        var command = new RelayCommand<string>(value => received = value, value => !string.IsNullOrEmpty(value));

        Assert.False(command.CanExecute(""));
        Assert.True(command.CanExecute("Bottom"));

        command.Execute("Bottom");
        Assert.Equal("Bottom", received);
    }
}
