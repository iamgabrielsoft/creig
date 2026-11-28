namespace CreigPlay.Presentation.Rendering;

public sealed record LyricRenderModel(
    string PrimaryText,
    string SecondaryText,
    bool HasWordTiming,
    IReadOnlyList<SweepSegment> Segments,
    TranslationLaneState Translation,
    bool IsPlainScrollable);
