using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;

namespace Slb.Planck.Acquisition.OpcUa.Services;

public interface IOpcUaDriverService
{
    Task<ConnectResponse> ConnectAnonymouslyAsync(ConnectAnonymouslyRequest request, CancellationToken token = default);
    Task CloseConnectionAsync(CloseConnectionRequest request, CancellationToken token = default);
    Task<ConnectionStateResponse> GetConnectionStateAsync(ConnectionStateRequest request, CancellationToken token = default);
}