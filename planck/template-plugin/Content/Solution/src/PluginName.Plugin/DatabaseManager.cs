#if(includeDB)
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PluginName.Repository.Data;

namespace Slb.Planck.PluginName
{
    public static class DatabaseManager
    {
        public static WebApplication Migrate(this WebApplication host)
        {
            using var scope = host.Services.CreateScope();
            using var databaseContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            databaseContext.Database.Migrate();

            return host;
        }
    }
}
#endif
