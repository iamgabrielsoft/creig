namespace CreigPlay.Rendering;

public sealed record RenderFrameSnapshot(
    string PrimaryText,
    string SecondaryText,
    double ProgressRatio,
    double ViewportWidth,
    bool IsWordSynced,
    DateTimeOffset CapturedAtUtc);
