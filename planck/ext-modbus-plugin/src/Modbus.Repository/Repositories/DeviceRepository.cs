using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;

namespace Modbus.Repository.Repositories;

/// <summary>
/// Implementation of the database Repository
/// </summary>
public class DeviceRepository : IDeviceRepository
{
    private readonly IServiceScopeFactory ScopeFactory;

    /// <summary>
    /// main constructor
    /// </summary>
    public DeviceRepository(IServiceScopeFactory scopeFactory)
    {
        ScopeFactory = scopeFactory;
    }

    /// <summary>
    /// create a new device
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task AddAsync(Device entity, CancellationToken cancellationToken)
    {
        if (entity == null)
        {
            return;
        }

        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        await dataContext.Devices.AddAsync(entity, cancellationToken);
        dataContext.SaveChanges();
    }

    /// <summary>
    /// remove an existing device
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    public async void Delete(string id, CancellationToken cancellationToken)
    {
        if (id == null)
        {
            return;
        }

        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        var device = await dataContext.Devices.FindAsync(new object[] { id }, cancellationToken);
        dataContext.Devices.Remove(device!);
        dataContext.SaveChanges();
    }

    /// <summary>
    /// returns all the devices in the database
    /// </summary>
    /// <param name="cancellationToken"></param>
    public async Task<List<Device>> GetAllAsync(CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await dataContext.Devices.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// returns the device with the given id
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    public async Task<Device> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        return await dataContext.Devices.FindAsync(new object[] { id }, cancellationToken);
    }

    /// <summary>
    /// modify an existing device
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    public void UpdateAsync(Device entity, CancellationToken cancellationToken)
    {
        if (entity == null)
        {
            return;
        }

        using var scope = ScopeFactory.CreateScope();
        var dataContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        dataContext.Devices.Update(entity);
        dataContext.SaveChanges();
    }
}
