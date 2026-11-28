namespace CreigPlay.Presentation.State;

public sealed class DragGestureTracker
{
    private DragSessionState _state = new(false, false, 0, 0);

    public DragSessionState Current => _state;

    public void PointerDown(double x, double y) =>
        _state = new DragSessionState(true, false, x, y);

    public bool PointerMove(double x, double y)
    {
        if (!_state.IsPointerDown)
            return false;

        if (!_state.IsDragging && _state.ExceedsThreshold(x, y))
            _state = _state with { IsDragging = true };

        return _state.IsDragging;
    }

    public bool PointerUp()
    {
        var wasClick = _state.IsPointerDown && !_state.IsDragging;
        _state = new DragSessionState(false, false, 0, 0);
        return wasClick;
    }
}
