using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class SpotifyCredentialsViewModelTests
{
    [Fact]
    public void AuthorizeCommand_EnabledOnlyWhenClientIdHasValidLength()
    {
        string? authorizedId = null;
        var vm = new SpotifyCredentialsViewModel(id => authorizedId = id, () => { });

        vm.ClientId = "short";
        Assert.False(vm.HasValidLength);
        Assert.False(vm.AuthorizeCommand.CanExecute(null));

        vm.ClientId = new string('a', 32);
        Assert.True(vm.HasValidLength);
        Assert.True(vm.AuthorizeCommand.CanExecute(null));

        vm.AuthorizeCommand.Execute(null);
        Assert.Equal(new string('a', 32), authorizedId);
    }
}
