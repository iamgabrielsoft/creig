namespace CreigPlay.Storage.Core.Settings;

public sealed record SettingsEnvelope(
    int SchemaVersion,
    SettingsSnapshot Settings,
    DateTimeOffset SavedAtUtc);
