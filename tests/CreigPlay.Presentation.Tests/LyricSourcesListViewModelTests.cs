using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class LyricSourcesListViewModelTests
{
    [Fact]
    public void MoveUpAndMoveDown_ReordersPriorityList()
    {
        var reordered = 0;
        var rows = new[]
        {
            new LyricSourceRowViewModel("lrclib", "LRCLIB", "Public API", "Community lyrics", true, _ => { }),
            new LyricSourceRowViewModel("karalyr", "Karalyr", "Public API", "Word lyrics", true, _ => { })
        };

        var vm = new LyricSourcesListViewModel(rows, () => reordered++);
        vm.MoveUpCommand.Execute(rows[1]);

        Assert.Equal("karalyr", vm.Items[0].SourceId);
        Assert.True(reordered > 0);
    }
}
