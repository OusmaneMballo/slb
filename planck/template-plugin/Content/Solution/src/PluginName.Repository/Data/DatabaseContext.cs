using Microsoft.EntityFrameworkCore;
using PluginName.Repository.Configuration;
using PluginName.Repository.Domains;

namespace PluginName.Repository.Data;

public class DatabaseContext : DbContext
{
    public DbSet<Item> Items { get; set; }
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new ItemConfiguration());
    }
}
