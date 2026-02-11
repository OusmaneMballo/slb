using Microsoft.EntityFrameworkCore;
using Modbus.Repository.Configurations;
using Modbus.Repository.Domains;

namespace Modbus.Repository.DataBase;

/// <summary>
/// the database context 
/// </summary>
public class DatabaseContext : DbContext
{
    /// <summary>
    /// all devices in the database
    /// </summary>
    public DbSet<Device> Devices { get; }

    /// <summary>
    /// All DeviceConfigurations in the database
    /// </summary>
    public DbSet<DeviceConfiguration> deviceConfigurations { get; }

    /// <summary>
    /// default constructor
    /// </summary>
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) 
    {
        Devices = Set<Device>();
        deviceConfigurations = Set<DeviceConfiguration>();
    }

    /// <summary>
    /// data modela creation
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new DeviceEntity());
        modelBuilder.ApplyConfiguration(new DeviceConfigurationEntity());
    }
}
