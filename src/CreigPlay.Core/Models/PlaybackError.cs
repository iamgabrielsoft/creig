namespace CreigPlay.Core.Models;

public sealed record PlaybackError(
    PlaybackErrorKind Kind,
    string Message,
    TimeSpan? RetryAfter = null,
    int? StatusCode = null);
