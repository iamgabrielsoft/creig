namespace CreigPlay.Core.Abstractions;

public interface ISettingsRepository<TSettings>
{
    TSettings Load();
    void Save(TSettings settings);
}
