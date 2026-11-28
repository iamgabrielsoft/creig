namespace CreigPlay.Core.Models;

public enum PlaybackErrorKind
{
    None = 0,
    AuthorizationRequired = 1,
    AuthorizationExpired = 2,
    PremiumRequired = 3,
    RateLimited = 4,
    NetworkOffline = 5,
    SessionUnavailable = 6,
    CommandRejected = 7,
    InvalidPayload = 8
}
