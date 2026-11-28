namespace CreigPlay.Lyrics.Matching;

public static class DurationPenaltyCalculator
{
    public const double VersionMismatchThresholdSeconds = 25.0;

    public static int ComputeDelta(double candidateSeconds, TimeSpan targetDuration)
    {
        if (targetDuration <= TimeSpan.Zero || candidateSeconds <= 0)
            return 0;

        var diff = Math.Abs(candidateSeconds - targetDuration.TotalSeconds);
        if (diff <= 3)
            return 20;
        if (diff <= 10)
            return 10;
        if (diff > VersionMismatchThresholdSeconds)
            return -30;
        return 0;
    }
}
