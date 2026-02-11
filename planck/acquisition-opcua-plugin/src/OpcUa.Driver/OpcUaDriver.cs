using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Slb.Planck.Apis.OpcUa.V1.Messages.Objects;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;
using Softing.Opc.Ua.Client;

namespace Slb.Acquisition.OpcUa.Driver;

public class OpcUaDriver : IOpcUaDriver
{
    readonly ILogger _logger;
    readonly IServiceProvider _serviceProvider;
    readonly UaApplication _application;

    public OpcUaDriver(ILogger<OpcUaDriver> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _application = UaApplication.Create("SlbOpcUa.Config.xml").Result;

        var clientLicensingStatus = _application.ActivateLicense(LicenseFeature.Client, "7NE2W-OZA3J-SNNKK-KLEVA-XGM9X");
        if (clientLicensingStatus != LicensingStatus.Ok)
        {
            _logger.LogError("Client license status is: {clientLicensingStatus}!", clientLicensingStatus);
        }
    }

    public async Task<(IOpcUaConnection?, ServerCertInfo?)> ConnectAnonymously(ConnectAnonymouslyRequest request, CancellationToken token = default)
    {
        var connection = new OpcUaConnection(_application, _serviceProvider.GetRequiredService<ILogger<OpcUaConnection>>());
        var cert = await connection.ConnectAnonymouslyAsync(request, token).ConfigureAwait(false);
        if (cert != null) return (null, cert);

        _logger.LogInformation("created OpcUa connection to: {uri}", request.Uri);
        return (connection, null);
    }

    public async Task CloseConnection(IOpcUaConnection connection)
    {
        var conn = (OpcUaConnection)connection;
        await conn.DisconnectAsync();
    }
}