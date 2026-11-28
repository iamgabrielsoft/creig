namespace CreigPlay.Storage.Core.Paths;

public sealed class SettingsPathResolver
{
    private readonly AppDataPaths _paths;

    public SettingsPathResolver(AppDataPaths? paths = null)
    {
        _paths = paths ?? new AppDataPaths();
    }

    public string Resolve(string? overridePath = null) =>
        string.IsNullOrWhiteSpace(overridePath) ? _paths.SettingsFile : overridePath;
}
