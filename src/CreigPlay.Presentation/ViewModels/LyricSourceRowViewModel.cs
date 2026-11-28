using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class LyricSourceRowViewModel : ViewModelBase
{
    private bool _enabled;
    private bool _canMoveUp;
    private bool _canMoveDown;
    private readonly Action<LyricSourceRowViewModel> _onToggled;

    public LyricSourceRowViewModel(
        string sourceId,
        string displayName,
        string apiBadge,
        string description,
        bool enabled,
        Action<LyricSourceRowViewModel> onToggled)
    {
        SourceId = sourceId;
        DisplayName = displayName;
        ApiBadge = apiBadge;
        Description = description;
        _enabled = enabled;
        _onToggled = onToggled;
    }

    public string SourceId { get; }
    public string DisplayName { get; }
    public string ApiBadge { get; }
    public string Description { get; }

    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (SetProperty(ref _enabled, value))
                _onToggled(this);
        }
    }

    public bool CanMoveUp
    {
        get => _canMoveUp;
        set => SetProperty(ref _canMoveUp, value);
    }

    public bool CanMoveDown
    {
        get => _canMoveDown;
        set => SetProperty(ref _canMoveDown, value);
    }
}
