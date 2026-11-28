namespace CreigPlay.Interop;

public sealed class SingleInstanceMutex : IDisposable
{
    private readonly Mutex _mutex;
    private bool _disposed;

    public SingleInstanceMutex(string name)
    {
        _mutex = new Mutex(initiallyOwned: true, name, out var createdNew);
        IsPrimaryInstance = createdNew;
    }

    public bool IsPrimaryInstance { get; }

    public void Dispose()
    {
        if (_disposed)
            return;

        if (IsPrimaryInstance)
            _mutex.ReleaseMutex();

        _mutex.Dispose();
        _disposed = true;
    }
}
