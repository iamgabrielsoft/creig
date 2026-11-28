namespace CreigPlay.Presentation.Rendering;

public sealed record TranslationLaneState(
    bool IsVisible,
    string Text,
    double SweepProgress,
    double FontSize);
