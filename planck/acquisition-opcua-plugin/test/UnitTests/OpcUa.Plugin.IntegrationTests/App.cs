using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using OpcUa.Plugin.Full.UnitTests.Utils;
using Slb.Planck.Acquisition.OpcUa;
using Slb.Planck.Apis.OpcUa.Client;
using Slb.Planck.Core.Logging;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Core.Messaging;
using Slb.Planck.Extensions.Application.Hosting.Testing;

namespace OpcUa.Plugin.Full.UnitTests
{
    public class App : IDisposable
    {
        private readonly App<Program> _app;
        private ITestOutputHelper? _output;

        public IOpcUaClient Client { get; }
        public ILogger Logger { get; }

        public App()
        {
            ServerHelper.StartServer();

            var mockBus = Substitute.For<IBusConnection>();
            Logger = PlanckLoggerFactory.CreateDelegatingLogger(x => _output?.WriteLine(x.FormattedOutput)).Logger;

            _app = new App<Program>(services =>
            {
                services.SwapLogger(Logger)
                    .SwapSingleton(mockBus)
                    .AddOpcUaPluginServices()
                    .AddAuthentication("default"); // Remove planck authentication
            });
            _app.Client.BaseAddress = new Uri("http://localhost/");
            Client = new OpcUaClient(_app.Client, mockBus, Logger);
        }

        internal App Init(ITestOutputHelper output)
        {
            _output ??= output;
            return this;
        }

        public void Dispose()
        {
            _app.Dispose();
            GC.SuppressFinalize(this);

            ServerHelper.StopServer();
        }

    }

}
