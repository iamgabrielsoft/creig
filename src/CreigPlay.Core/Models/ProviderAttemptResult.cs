namespace CreigPlay.Core.Models;

public sealed record ProviderAttemptResult(
    string SourceId,
    string Outcome,
    long ElapsedMilliseconds,
    int LineCount,
    int WordLineCount);
