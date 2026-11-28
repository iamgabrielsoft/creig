using CreigPlay.Presentation.Commands;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class CompositeCommandTests
{
    [Fact]
    public void Execute_RunsAllRegisteredChildCommands()
    {
        var hits = 0;
        var composite = new CompositeCommand();
        var c1 = new RelayCommand(() => hits += 1);
        var c2 = new RelayCommand(() => hits += 10);

        composite.Register(c1);
        composite.Register(c2);
        composite.Execute(null);

        Assert.Equal(11, hits);
    }
}
