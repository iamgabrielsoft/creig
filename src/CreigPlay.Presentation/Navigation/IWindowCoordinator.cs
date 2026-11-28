namespace CreigPlay.Presentation.Navigation;

public interface IWindowCoordinator
{
    void Show(OverlayWindowRole role);
    void Hide(OverlayWindowRole role);
    bool IsVisible(OverlayWindowRole role);
}
