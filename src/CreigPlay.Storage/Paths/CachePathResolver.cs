namespace CreigPlay.Storage.Core.Paths;

public sealed class CachePathResolver
{
    private readonly AppDataPaths _paths;

    public CachePathResolver(AppDataPaths? paths = null)
    {
        _paths = paths ?? new AppDataPaths();
    }

    public string ResolveDirectory(string? overrideDirectory = null) =>
        string.IsNullOrWhiteSpace(overrideDirectory) ? _paths.LyricsCacheDirectory : overrideDirectory;

    public string ResolveEntryFile(string cacheKey, string? overrideDirectory = null) =>
        Path.Combine(ResolveDirectory(overrideDirectory), cacheKey + ".json");
}
