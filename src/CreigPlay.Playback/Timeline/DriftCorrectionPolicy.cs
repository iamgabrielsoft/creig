namespace CreigPlay.Playback.Engine.Timeline;

public sealed class DriftCorrectionPolicy
{
    public TimeSpan DriftTolerance { get; init; } = TimeSpan.FromMilliseconds(350);

    public TimeSpan Reconcile(TimeSpan predicted, TimeSpan observed)
    {
        var drift = (observed - predicted).Duration();
        return drift > DriftTolerance ? observed : predicted;
    }
}
