using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Time;
using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.State;

public sealed class NotificationBannerQueue : ViewModelBase
{
    private readonly IClock _clock;
    private NotificationBanner? _active;

    public NotificationBannerQueue(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    public NotificationBanner? Active
    {
        get => _active;
        private set => SetProperty(ref _active, value);
    }

    public void ShowInfo(string title, string message) =>
        Active = new NotificationBanner(title, message, false, _clock.UtcNow);

    public void ShowError(string title, string message) =>
        Active = new NotificationBanner(title, message, true, _clock.UtcNow);

    public void Dismiss() => Active = null;
}
