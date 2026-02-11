using Slb.Planck.Apis.OpcUa.V1.Messages.Objects;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;

namespace Slb.Acquisition.OpcUa.Driver;

public interface IOpcUaDriver
{
    Task<(IOpcUaConnection?, ServerCertInfo?)> ConnectAnonymously(ConnectAnonymouslyRequest request, CancellationToken token = default);

	Task CloseConnection(IOpcUaConnection connection);

}