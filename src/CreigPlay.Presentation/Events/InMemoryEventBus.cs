namespace CreigPlay.Presentation.Events;

public sealed class InMemoryEventBus : IEventBus
{
    private readonly object _gate = new();
    private readonly Dictionary<Type, List<Delegate>> _subscribers = new();

    public IDisposable Subscribe<TEvent>(Action<TEvent> handler)
    {
        lock (_gate)
        {
            if (!_subscribers.TryGetValue(typeof(TEvent), out var list))
            {
                list = new List<Delegate>();
                _subscribers[typeof(TEvent)] = list;
            }

            list.Add(handler);
        }

        return new Subscription(() => Unsubscribe(handler));
    }

    public void Publish<TEvent>(TEvent message)
    {
        Delegate[] snapshot;
        lock (_gate)
        {
            if (!_subscribers.TryGetValue(typeof(TEvent), out var list) || list.Count == 0)
                return;

            snapshot = list.ToArray();
        }

        foreach (var entry in snapshot)
            ((Action<TEvent>)entry)(message);
    }

    private void Unsubscribe<TEvent>(Action<TEvent> handler)
    {
        lock (_gate)
        {
            if (_subscribers.TryGetValue(typeof(TEvent), out var list))
                list.Remove(handler);
        }
    }

    private sealed class Subscription(Action dispose) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            dispose();
        }
    }
}
