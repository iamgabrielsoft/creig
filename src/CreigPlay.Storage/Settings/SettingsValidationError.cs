namespace CreigPlay.Storage.Core.Settings;

public sealed record SettingsValidationError(string PropertyName, string Message);
