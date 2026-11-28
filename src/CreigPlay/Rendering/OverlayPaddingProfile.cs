using System.Windows;

namespace CreigPlay.Rendering;

public sealed record OverlayPaddingProfile(Thickness Padding, double CornerRadius)
{
    public static OverlayPaddingProfile Standard => new(new Thickness(22, 12, 22, 12), 18.0);
    public static OverlayPaddingProfile Compact => new(new Thickness(14, 8, 14, 8), 12.0);
    public static OverlayPaddingProfile Minimal => new(new Thickness(8, 4, 8, 4), 8.0);
}
