using System.Collections.Concurrent;
using Slb.Acquisition.OpcUa.Driver;
using Slb.Planck.Apis.OpcUa.V1.Messages.Objects;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;

namespace Slb.Planck.Acquisition.OpcUa.Services;

public class OpcUaDriverService : IOpcUaDriverService
{
    private readonly IOpcUaDriver _driver;
    private readonly ConcurrentDictionary<Guid, IOpcUaConnection> _connections = new();

    public OpcUaDriverService(IOpcUaDriver driver)
    {
        _driver = driver;
    }

    public async Task<ConnectResponse> ConnectAnonymouslyAsync(ConnectAnonymouslyRequest request,
        CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        Guid? connectionId = null;
        var (connection, cert) = await _driver.ConnectAnonymously(request, token);
        if (connection != null)
        {
            var id = Guid.NewGuid();
            _connections.TryAdd(id, connection);
            connectionId = id;
        }

        return new ConnectResponse() { ConnectionId = connectionId.ToString(), ServerCertInfo = cert };
    }

    public async Task CloseConnectionAsync(CloseConnectionRequest request, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var id = Guid.Parse(request.ConnectionId);
        if (_connections.TryGetValue(id, out var connection))
        {
            await _driver.CloseConnection(connection);
            _connections.Remove(id, out _);
            return;
        }

        throw new ConnectionNotFoundException($"Can not find connection of Id: {id}", request.ConnectionId);
    }

    public async Task<ConnectionStateResponse> GetConnectionStateAsync(ConnectionStateRequest request, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var id = Guid.Parse(request.ConnectionId);
        if (_connections.TryGetValue(id, out var connection))
        {
            var isConnected = connection.IsConnected;
            return await Task.FromResult(new ConnectionStateResponse() { IsConnected = isConnected, ConnectionGuid = id.ToString() });
        }

        throw new ConnectionNotFoundException($"Can not find connection of Id: {id}", request.ConnectionId);
    }

}