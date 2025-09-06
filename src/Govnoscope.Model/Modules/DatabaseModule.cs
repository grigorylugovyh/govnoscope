using Govnoscope.Model.Database;
using Govnoscope.Model.Settings.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace Govnoscope.Model.Modules;

public static class DatabaseModule
{
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddTransient<GovnoscopeDbContext>(s =>
        {
            var settings = s.GetService<IDatabaseSettingsProvider>();
            return new GovnoscopeDbContext(settings!.ConnectionString);
        });
        
        //services.AddTransient<IRepository, Repository>();
    }
}