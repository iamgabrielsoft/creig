namespace CreigPlay.Core.Models;

public readonly record struct OverlayCoordinates(double Left, double Top)
{
    public bool IsFinite => double.IsFinite(Left) && double.IsFinite(Top);
}
