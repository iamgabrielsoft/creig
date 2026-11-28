using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Timeline;

public static class WordSweepCalculator
{
    public static double ComputeLineProgress(IReadOnlyList<LyricWord> words, TimeSpan position)
    {
        if (words.Count == 0)
            return 0.0;

        var totalWeight = 0.0;
        var completedWeight = 0.0;

        foreach (var word in words)
        {
            var weight = Math.Max(1, word.Text.Length);
            totalWeight += weight;
            completedWeight += weight * word.ProgressAt(position);
        }

        return totalWeight > 0 ? Math.Clamp(completedWeight / totalWeight, 0.0, 1.0) : 0.0;
    }
}
