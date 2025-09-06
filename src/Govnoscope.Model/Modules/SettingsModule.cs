using Govnoscope.Model.Settings.Entities;
using Govnoscope.Model.Settings.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace Govnoscope.Model.Modules;

public static class SettingsModule
{
    public static void AddSettings(this IServiceCollection services, SettingsModel settings)
    {
        services.AddSingleton(settings);
        services.AddSingleton<IDatabaseSettingsProvider, DatabaseSettingsProvider>();
        services.AddSingleton<ITelegramSettingsProvider, TelegramSettingsProvider>();
    }
}