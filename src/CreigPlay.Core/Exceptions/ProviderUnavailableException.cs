namespace CreigPlay.Core.Exceptions;

public sealed class ProviderUnavailableException : CreigPlayException
{
    public ProviderUnavailableException(string sourceId, TimeSpan retryAfter, string? message = null)
        : base(message ?? $"Provider '{sourceId}' is unavailable.")
    {
        SourceId = sourceId;
        RetryAfter = retryAfter > TimeSpan.Zero ? retryAfter : TimeSpan.FromSeconds(1);
    }

    public string SourceId { get; }
    public TimeSpan RetryAfter { get; }
}
