namespace CreigPlay.Core.Models;

public sealed record LyricTimelinePoint(
    int ActiveIndex,
    LyricLine? ActiveLine,
    LyricLine? NextLine,
    double LineProgress);
