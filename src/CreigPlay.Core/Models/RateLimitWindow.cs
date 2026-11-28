namespace CreigPlay.Core.Models;

public sealed record RateLimitWindow(DateTimeOffset RetryAfterUtc, string? Reason = null)
{
    public bool IsBlocked(DateTimeOffset nowUtc) => nowUtc < RetryAfterUtc;

    public TimeSpan Remaining(DateTimeOffset nowUtc) =>
        RetryAfterUtc > nowUtc ? RetryAfterUtc - nowUtc : TimeSpan.Zero;
}
