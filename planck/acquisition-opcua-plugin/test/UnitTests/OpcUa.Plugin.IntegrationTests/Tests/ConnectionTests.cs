using OpcUa.Plugin.Full.UnitTests.Utils;
using Slb.Planck.Apis.OpcUa.V1.Messages.Rpc;
using Slb.Planck.Core.Logging.Abstractions;

namespace OpcUa.Plugin.Full.UnitTests.Tests;

public class ConnectionTests : IClassFixture<App>
{
    private readonly App _app;

    public ConnectionTests(App app, ITestOutputHelper output)
    {
        _app = app.Init(output);
        _app.Logger.LogInformation($">> run OpcUa connectionId test...");
    }


    public async Task ClientConnectionTest()
    {
        var connectionId = await Connect();
        Assert.NotNull(connectionId);

        var isConnected = await GetConnectionStatus(connectionId);
        Assert.True(isConnected, "OpcUa Connection status should be connected");

        await CloseConnection(connectionId);
        var err = await TestHelper.AssertThrowException(async () =>
            isConnected = await GetConnectionStatus(connectionId!), "ConnectionNotFoundException");
        _app.Logger.LogInformation(err);
    }

    private async Task<string?> Connect()
    {
        string? connectionId = null;

        await TestHelper.TryApiCall(async () =>
        {
            var response = await _app.Client.ConnectAnonymouslyAsync(new ConnectAnonymouslyRequest()
            {
                ApplicationId = "FullTestClient",
                Uri = "opc.tcp://localhost:61510/SampleServer"
            });
            connectionId = response?.ConnectionId;
        }, _app.Logger);

        return connectionId;
    }

    private async Task<bool> GetConnectionStatus(string connection)
    {
        var resp = await _app.Client.GetConnectionStateAsync(new ConnectionStateRequest()
        {
            ConnectionId = connection
        });
        return resp.IsConnected;
    }

    private async Task CloseConnection(string connectionId)
    {
        await _app.Client.CloseConnectionAsync(new CloseConnectionRequest()
        {
            ConnectionId = connectionId
        });
    }

}