namespace CreigPlay.Presentation.Base;

public interface IUiDispatcher
{
    bool CheckAccess();
    void Invoke(Action action);
    Task InvokeAsync(Action action, CancellationToken cancellationToken = default);
}
