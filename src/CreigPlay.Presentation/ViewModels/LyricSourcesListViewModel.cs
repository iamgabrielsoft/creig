using System.Collections.ObjectModel;
using System.Windows.Input;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class LyricSourcesListViewModel : ViewModelBase
{
    private readonly Action _onOrderChanged;

    public LyricSourcesListViewModel(IEnumerable<LyricSourceRowViewModel> items, Action onOrderChanged)
    {
        _onOrderChanged = onOrderChanged;
        Items = new ObservableCollection<LyricSourceRowViewModel>(items);
        MoveUpCommand = new RelayCommand<LyricSourceRowViewModel>(MoveUp);
        MoveDownCommand = new RelayCommand<LyricSourceRowViewModel>(MoveDown);
        UpdateMoveFlags();
    }

    public ObservableCollection<LyricSourceRowViewModel> Items { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    private void MoveUp(LyricSourceRowViewModel? item)
    {
        if (item is null)
            return;

        var index = Items.IndexOf(item);
        if (index <= 0)
            return;

        Items.Move(index, index - 1);
        UpdateMoveFlags();
        _onOrderChanged();
    }

    private void MoveDown(LyricSourceRowViewModel? item)
    {
        if (item is null)
            return;

        var index = Items.IndexOf(item);
        if (index < 0 || index >= Items.Count - 1)
            return;

        Items.Move(index, index + 1);
        UpdateMoveFlags();
        _onOrderChanged();
    }

    private void UpdateMoveFlags()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            Items[i].CanMoveUp = i > 0;
            Items[i].CanMoveDown = i < Items.Count - 1;
        }
    }
}
