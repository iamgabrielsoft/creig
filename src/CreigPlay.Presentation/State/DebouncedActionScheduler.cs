namespace CreigPlay.Presentation.State;

public sealed class DebouncedActionScheduler : IDisposable
{
    private readonly TimeSpan _delay;
    private readonly object _gate = new();
    private CancellationTokenSource? _pending;

    public DebouncedActionScheduler(TimeSpan delay)
    {
        _delay = delay;
    }

    public void Schedule(Action action)
    {
        CancellationTokenSource cts;
        lock (_gate)
        {
            _pending?.Cancel();
            _pending?.Dispose();
            cts = new CancellationTokenSource();
            _pending = cts;
        }

        _ = RunAsync(action, cts.Token);
    }

    private async Task RunAsync(Action action, CancellationToken token)
    {
        try
        {
            await Task.Delay(_delay, token);
            if (!token.IsCancellationRequested)
                action();
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _pending?.Cancel();
            _pending?.Dispose();
            _pending = null;
        }
    }
}
