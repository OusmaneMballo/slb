using Microsoft.AspNetCore.Mvc;
using Slb.Planck.Acquisition.OpcUa.Services;
using Slb.Planck.Apis.OpcUa.V1;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;
using Slb.Planck.Core.Application.Hosting.Filters;

namespace Slb.Planck.Acquisition.OpcUa.Controllers;

[ApiController]
[ModelLogging(SerializerProviderType = typeof(ControllerSerializers), Consolidate = true)]
public class OpcUaController : OpcUaControllerBase
{
    private readonly IOpcUaDriverService _opcUaDriverService;
    private class ControllerSerializers: ModelSerializerProviderBase
    {
        public ControllerSerializers()
        {
            Add(ToJson<ConnectAnonymouslyRequest>());
            Add(ToJson<ConnectResponse>());
            Add(ToJson<CloseConnectionRequest>());
            Add(ToJson<ConnectionStateRequest>());
            Add(ToJson<ConnectionStateResponse>());
            //Add(ToJson<ConnectWithCredentialsRequest>()); todo: custom log
            //Add(ToJson<ConnectWithCertificateRequest>());
            Add(ToJson<TrustServerCertificateRequest>());
            Add(ToJson<CreateSubscriptionRequest>());
            Add(ToJson<CreateSubscriptionResponse>());
            Add(ToJson<UnsubscribeRequest>());
            Add(ToJson<ReadNodesRequest>());
            Add(ToJson<ReadNodesResponse>());
            Add(ToJson<AddOrUpdateSubscriptionNodesRequest>());
            Add(ToJson<RemoveSubscriptionNodesRequest>());
        }
    }
    public OpcUaController(IOpcUaDriverService opcUaDriverService)
    {
        _opcUaDriverService = opcUaDriverService;
    }

    public override Task<ConnectResponse> ConnectAnonymously(ConnectAnonymouslyRequest request, CancellationToken cancellationToken) => _opcUaDriverService.ConnectAnonymouslyAsync(request, cancellationToken);

    public override Task CloseConnection(CloseConnectionRequest request, CancellationToken cancellationToken) => _opcUaDriverService.CloseConnectionAsync(request, cancellationToken);

    public override Task<ConnectionStateResponse> GetConnectionState(ConnectionStateRequest request, CancellationToken cancellationToken) => _opcUaDriverService.GetConnectionStateAsync(request, cancellationToken);

    public override Task<CreateSubscriptionResponse> CreateSubscription(CreateSubscriptionRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task Unsubscribe(UnsubscribeRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task AddOrUpdateSubscriptionNodes(AddOrUpdateSubscriptionNodesRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task RemoveSubscriptionNodes(RemoveSubscriptionNodesRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task<ReadNodesResponse> ReadNodes(ReadNodesRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task<ConnectResponse> ConnectWithCredentials(ConnectWithCredentialsRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task<ConnectResponse> ConnectWithCertificate(ConnectWithCertificateRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

    public override Task TrustServerCertificate(TrustServerCertificateRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();

}