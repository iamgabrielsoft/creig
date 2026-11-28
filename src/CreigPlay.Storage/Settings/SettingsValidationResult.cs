namespace CreigPlay.Storage.Core.Settings;

public sealed record SettingsValidationResult(IReadOnlyList<SettingsValidationError> Errors)
{
    public bool IsValid => Errors.Count == 0;
}
