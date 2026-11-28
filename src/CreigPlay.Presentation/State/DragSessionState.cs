namespace CreigPlay.Presentation.State;

public sealed record DragSessionState(
    bool IsPointerDown,
    bool IsDragging,
    double StartX,
    double StartY,
    double DragThresholdPixels = 4.0)
{
    public bool ExceedsThreshold(double currentX, double currentY) =>
        Math.Abs(currentX - StartX) >= DragThresholdPixels ||
        Math.Abs(currentY - StartY) >= DragThresholdPixels;
}
