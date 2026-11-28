namespace CreigPlay.Core.Time;

public static class TimelineMath
{
    public static TimeSpan Clamp(TimeSpan value, TimeSpan min, TimeSpan max)
    {
        if (value < min)
            return min;
        if (value > max)
            return max;
        return value;
    }

    public static TimeSpan Max(TimeSpan left, TimeSpan right) => left >= right ? left : right;

    public static TimeSpan Min(TimeSpan left, TimeSpan right) => left <= right ? left : right;

    public static double Lerp(double start, double end, double t) =>
        start + (end - start) * Math.Clamp(t, 0.0, 1.0);
}
