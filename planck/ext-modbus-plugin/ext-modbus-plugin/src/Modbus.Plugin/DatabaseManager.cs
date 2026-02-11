using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modbus.Repository.DataBase;

namespace Slb.Planck.Modbus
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
