
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.AuditTrail;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.Connection;

public class ModbusConnectionService : IModbusConnectionService, IDisposable
{
    private readonly IModbusDriverClientFactory _factory;
    private readonly IAuditTrailService _auditTrailService;
    private readonly ILogger _logger;
    private readonly Dictionary<string, ModbusDriverClient> _clients = new();

    public ModbusConnectionService(
        IModbusDriverClientFactory factory,
        IAuditTrailService auditTrailService,
        ILogger logger)
    {
        _factory = factory.ThrowIfNull<IModbusDriverClientFactory>(nameof(factory));
        _auditTrailService = auditTrailService.ThrowIfNull(nameof(auditTrailService));
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public bool Create(string id, string deviceName, string address, int port)
    {
        _logger.LogInformation($"ModbusConnectionService - Create client: {id} / {address}:{port}");

        var client = _factory.CreateClient(id, deviceName, address, port);
        if (client == null)
        {
            _logger.LogError($"ModbusConnectionService - Modbus client failed to create");
            return false;
        }

        _clients.Add(id, client);
        _auditTrailService.LogDeviceCreated(id, address, port);
        return true;
    }

    public ModbusDriverClient GetClientById(string id)
    {
        if (_clients.TryGetValue(id, out var client))
        {
            return client;
        }
        else
        {
            _logger.LogError($"ModbusConnectionService - no client with id: {id}");
            return null;
        }
    }

    public bool Update(string id, string config)
    {
        _logger.LogInformation($"ModbusConnectionService - Update client: {id}");
        if (_clients.TryGetValue(id, out var driver))
        {
            //TODO need to stop ?
            driver.UpdateConfig(config);
            return true;
        }
        _logger.LogError($"ModbusConnectionService - no client with id: {id}");
        return false;
    }

    public bool Start(string id)
    {
        _logger.LogInformation($"ModbusConnectionService - Start client: {id}");
        if (_clients.TryGetValue(id, out var driver))
        {
            driver.Start();
            _auditTrailService.LogDeviceStarted(id);
            return true;
        }

        _logger.LogError($"ModbusConnectionService - no client with id: {id}");
        return false;
    }

    public bool Stop(string id)
    {
        _logger.LogInformation($"ModbusConnectionService - Stop client: {id}");
        if (_clients.TryGetValue(id, out var driver))
        {
            driver.Stop();
            _auditTrailService.LogDeviceStopped(id);
            return true;
        }

        _logger.LogError($"ModbusConnectionService - no client with id: {id}");
        return false;
    }

    public bool Delete(string id)
    {
        _logger.LogInformation($"ModbusConnectionService - Delete client: {id}");
        if (_clients.Remove(id, out var driver))
        {
            driver.Dispose();
            _auditTrailService.LogDeviceDeleted(id);
            return true;
        }

        _logger.LogError($"ModbusConnectionService - no client with id: {id}");
        return false;
    }

    #region IDisposable implementation
    ~ModbusConnectionService()
    {
        Dispose(false);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var client in _clients)
            {
                client.Value.Dispose();
            }
            _clients.Clear();
        }
    }
    #endregion
}