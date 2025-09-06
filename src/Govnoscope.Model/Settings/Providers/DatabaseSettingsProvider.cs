using Govnoscope.Model.Settings.Entities;

namespace Govnoscope.Model.Settings.Providers;

public interface IDatabaseSettingsProvider
{
    public string ConnectionString { get; }
}

public sealed class DatabaseSettingsProvider(SettingsModel settings) : IDatabaseSettingsProvider
{
    public string ConnectionString => settings.Database.ConnectionString;
}