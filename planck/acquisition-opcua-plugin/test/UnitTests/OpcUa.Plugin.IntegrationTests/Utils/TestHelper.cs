using System.Text.Json.Nodes;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Core.Messaging.Common;

namespace OpcUa.Plugin.Full.UnitTests.Utils;

public class TestHelper
{
    public static async Task<string> AssertThrowException(Func<Task> func, string exceptionType)
    {
        var exception = await Assert.ThrowsAsync<ApiException>(func);
        var resp = JsonNode.Parse(exception.Response)!.AsObject();
        Assert.True(resp.TryGetPropertyValue("error", out var errorObj), "response obj has the 'error' property");
        var error = errorObj!.AsObject();
        Assert.True(error.TryGetPropertyValue("exception", out var exceptType), "error obj has the 'exception' property");
        Assert.True(error.TryGetPropertyValue("message", out var message), "error obj has the 'message' property");
        Assert.True(exceptType!.GetValue<string>() == exceptionType, $"the exception type is {exceptType}");
        return message!.GetValue<string>();
    }

    public static async Task TryApiCall(Func<Task> apiCall, ILogger logger, int tries = 10, int interval = 1000)
    {
        var count = 0;

        do
        {
            try
            {
                await apiCall();
                return;
            }
            catch (Exception e)
            {
                logger?.LogInformation($"wait for the OpcUa server response, retry 1s later (tried times: {count + 1}), exception:{e.Message}");
                await Task.Delay(interval);
            }
        } while (count++ < tries);

        throw new Exception($"can not connect to the OpcUa server after trying {tries} times");
    }
}