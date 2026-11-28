using System.Collections.ObjectModel;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Hotkeys;

namespace CreigPlay.Presentation.ViewModels;

public sealed class HotkeySettingsViewModel : ViewModelBase
{
    public HotkeySettingsViewModel(IEnumerable<HotkeyBinding>? initialBindings = null)
    {
        Bindings = new ObservableCollection<HotkeyBinding>(initialBindings ?? HotkeyBindingCatalog.Defaults);
    }

    public ObservableCollection<HotkeyBinding> Bindings { get; }

    public bool TryUpdateBinding(HotkeyAction action, HotkeyGesture newGesture)
    {
        var candidate = new HotkeyBinding(action, newGesture, true);
        if (HotkeyBindingCatalog.HasConflict(Bindings, candidate))
            return false;

        for (var i = 0; i < Bindings.Count; i++)
        {
            if (Bindings[i].Action == action)
            {
                Bindings[i] = candidate;
                return true;
            }
        }

        Bindings.Add(candidate);
        return true;
    }
}
