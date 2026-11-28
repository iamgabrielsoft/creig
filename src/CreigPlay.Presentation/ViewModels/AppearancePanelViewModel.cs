using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class AppearancePanelViewModel : ViewModelBase
{
    public AppearancePanelViewModel(
        TypographyViewModel typography,
        ColorPaletteViewModel colors,
        OpacityControlViewModel opacity,
        OverlayWidthViewModel width,
        PlacementSelectorViewModel placement,
        ThemeSelectorViewModel themes)
    {
        Typography = typography;
        Colors = colors;
        Opacity = opacity;
        Width = width;
        Placement = placement;
        Themes = themes;
    }

    public TypographyViewModel Typography { get; }
    public ColorPaletteViewModel Colors { get; }
    public OpacityControlViewModel Opacity { get; }
    public OverlayWidthViewModel Width { get; }
    public PlacementSelectorViewModel Placement { get; }
    public ThemeSelectorViewModel Themes { get; }
}
