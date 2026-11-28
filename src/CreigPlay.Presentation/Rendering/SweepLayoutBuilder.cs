using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Rendering;

public static class SweepLayoutBuilder
{
    public static IReadOnlyList<SweepSegment> Build(LyricLine line, TimeSpan position)
    {
        if (line.Words.Count == 0)
            return [new SweepSegment(line.Text, 1.0, Math.Max(1, line.Text.Length))];

        var segments = new SweepSegment[line.Words.Count];
        for (var i = 0; i < line.Words.Count; i++)
        {
            var word = line.Words[i];
            segments[i] = new SweepSegment(word.Text, word.ProgressAt(position), Math.Max(1, word.Text.Length));
        }

        return segments;
    }

    public static double AggregateProgress(IReadOnlyList<SweepSegment> segments)
    {
        if (segments.Count == 0)
            return 0.0;

        var totalWeight = 0.0;
        var completed = 0.0;
        foreach (var segment in segments)
        {
            totalWeight += segment.Weight;
            completed += segment.Weight * segment.Progress;
        }

        return totalWeight > 0 ? Math.Clamp(completed / totalWeight, 0.0, 1.0) : 0.0;
    }
}
