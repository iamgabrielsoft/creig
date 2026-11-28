using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Timeline;

public static class NextLineSelector
{
    public static LyricLine? Select(IReadOnlyList<LyricLine> lines, int activeIndex)
    {
        var nextIndex = activeIndex + 1;
        return nextIndex >= 0 && nextIndex < lines.Count ? lines[nextIndex] : null;
    }
}
