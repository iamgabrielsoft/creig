using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class LyricOffsetViewModelTests
{
    [Fact]
    public void NudgeAndReset_UpdatesOffsetAndInvokesCallback()
    {
        var observed = 0.0;
        var vm = new LyricOffsetViewModel(value => observed = value);

        vm.NudgeLaterCommand.Execute(null);
        Assert.True(vm.OffsetSeconds > 0);
        Assert.Equal(vm.OffsetSeconds, observed);

        vm.ResetCommand.Execute(null);
        Assert.Equal(0.0, vm.OffsetSeconds);
    }
}
