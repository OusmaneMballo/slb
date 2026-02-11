using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;
using Modbus.Repository.Repositories;

namespace Slb.Planck.Modbus.Repository.Repositories;

/// <summary>
/// Implementation of the database Repository by MappingConfiguration Entity
/// </summary>
public class DeviceConfigurationRepository : IDeviceConfigurationRepository
{
    private readonly IServiceScopeFactory ScopeFactory;

    /// <summary>
    /// DeviceConfigurationRepository constructor
    /// </summary>
    /// <param name="scopeFactory"></param>
    public DeviceConfigurationRepository(IServiceScopeFactory scopeFactory)
    {
        ScopeFactory = scopeFactory;
    }
    /// <summary>
    /// Add DeviceConfiguration into the database
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<string> AddAsync(DeviceConfiguration entity, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        if (IsConfigurationExist(dataContext, entity.Title))
        {
            throw new InvalidOperationException($"Configuration '{entity.Title}' already exist!");
        }

        await dataContext.deviceConfigurations.AddAsync(entity, cancellationToken);
        dataContext.SaveChanges();
        return entity.Id;
    }

    /// <summary>
    /// Delete a DeviceConfiguration into the database
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    public async void Delete(string id, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var deviceConfig = await dataContext.deviceConfigurations.FindAsync(new object[] { id }, cancellationToken);

        if (deviceConfig != null)
        {
            dataContext.deviceConfigurations.Remove(deviceConfig!);
            dataContext.SaveChanges();
        }
    }

    /// <summary>
    /// Get all DeviceConfigurations in the database
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<DeviceConfiguration>> GetAllAsync(CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await dataContext.deviceConfigurations.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get DeviceConfiguration by Id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<DeviceConfiguration> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        return await dataContext.deviceConfigurations.FindAsync(new object[] { id }, cancellationToken);
    }

    private static bool IsConfigurationExist(DatabaseContext dataContext, string title)
    {
        return dataContext.deviceConfigurations.Any(e => e.Title == title);
    }
}
