using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Timeline;

public static class ActiveLineSelector
{
    public static int SelectIndex(IReadOnlyList<LyricLine> lines, TimeSpan position)
    {
        if (lines.Count == 0)
            return -1;

        var active = -1;
        for (var i = 0; i < lines.Count; i++)
        {
            if (lines[i].Start <= position)
                active = i;
            else
                break;
        }

        return active;
    }
}
