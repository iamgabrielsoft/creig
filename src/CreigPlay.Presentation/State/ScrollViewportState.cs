namespace CreigPlay.Presentation.State;

public sealed record ScrollViewportState(
    bool IsScrollable,
    double VerticalOffset,
    double ViewportHeight,
    double ExtentHeight)
{
    public static ScrollViewportState NonScrollable { get; } = new(false, 0, 0, 0);
}
