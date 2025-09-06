using Microsoft.EntityFrameworkCore.Design;

namespace Govnoscope.Model.Database;

internal sealed class GovnoscopeDbContextFactory : IDesignTimeDbContextFactory<GovnoscopeDbContext>
{
    public GovnoscopeDbContext CreateDbContext(string[] args)
    {
        return new GovnoscopeDbContext(string.Empty);
    }
}