namespace CreigPlay.Core.Exceptions;

public sealed class AuthorizationRequiredException : CreigPlayException
{
    public AuthorizationRequiredException(string localizationKey, string? message = null)
        : base(message ?? localizationKey)
    {
        LocalizationKey = localizationKey;
    }

    public string LocalizationKey { get; }
}
