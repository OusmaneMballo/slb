using System.IO.Compression;

using Microsoft.Extensions.Logging;

using Moq;
using Xunit;

using Slb.Planck.Apis.AppStore.Client;
using Slb.Prism.RO.Service.Fuse.WebApi;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class PluginPackBuildServiceTests
{
    private readonly Mock<IPluginService> _pluginMock = new Mock<IPluginService>();
    private readonly Mock<IBuildService> _buildServiceMock = new Mock<IBuildService>();
    private readonly Mock<IAppStoreRpcClient> _appStoreClientMock = new Mock<IAppStoreRpcClient>();
    private readonly Mock<IConfigResolver> _configMock = new Mock<IConfigResolver>();
    private readonly Mock<ILogger> _loggerMock = new Mock<ILogger>();

    private readonly PluginPackBuildService _packBuildService;

    public PluginPackBuildServiceTests()
    {
        _configMock.Setup(s => s.PluginDownloadUrl).Returns("https://example.com");

        _pluginMock.Setup(s => s.GetPluginByExternalId(It.IsAny<string>())).Returns((Plugin)null);
        var pl1 = new Plugin() { Id = Guid.NewGuid().ToString(), PluginId = "slb-1" };
        _pluginMock.Setup(s => s.GetPluginByExternalId("slb-1")).Returns(pl1);
        var pl2 = new Plugin() { Id = Guid.NewGuid().ToString(), PluginId = "slb-2" };
        _pluginMock.Setup(s => s.GetPluginByExternalId("slb-2")).Returns(pl1);

        _buildServiceMock.Setup(s => s.CreateBuildAsync(It.IsAny<Build>(), It.IsAny<CancellationToken>())).ReturnsAsync((Build b, CancellationToken t) => b);

        _packBuildService = new PluginPackBuildService(_pluginMock.Object, _buildServiceMock.Object, _appStoreClientMock.Object, _configMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task ShouldThrowException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _packBuildService.CreatePluginPack(null, new Build()));
        await Assert.ThrowsAsync<ArgumentException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.Plugin }, null));

        await Assert.ThrowsAsync<ArgumentNullException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.PluginPack }, null));
        await Assert.ThrowsAsync<ValidationProblemDetailsException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.PluginPack }, new Build()));
        await Assert.ThrowsAsync<ValidationProblemDetailsException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.PluginPack }, new Build() { Version = "invalid" }));
        await Assert.ThrowsAsync<ValidationProblemDetailsException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.PluginPack, Plugins = Array.Empty<string>() }, new Build() { Version = "1.2.3" }));
        await Assert.ThrowsAsync<ValidationProblemDetailsException>(() => _packBuildService.CreatePluginPack(new Plugin() { PluginType = WellKnownPluginTypes.PluginPack, Plugins = new[] { "slb-1", "missing" } }, new Build() { Version = "1.0.0" }));
    }

    [Fact]
    public async Task ShouldCreateBuild()
    {
        var pluginPack = new Plugin()
        {
            PluginId = "slb-pack",
            Name = "Test Plugin Pack",
            PluginType = WellKnownPluginTypes.PluginPack,
            Plugins = new[] { "slb-1", "slb-2" },
            Platforms = new[] { "drillops:1.0.0" }
        };

        var build = new Build()
        {
            Version = "1.0.0",
            ShortDescription = "This is a test",
        };

        var packName = $"{pluginPack.PluginId}-{build.Version}.plx";

        string manifest = null;
        _appStoreClientMock.Setup(m => m.UploadAsync(It.IsAny<FileParameter>(), It.IsAny<CancellationToken>()))
            .Callback<FileParameter, CancellationToken>((f, c) =>
            {
                Assert.NotNull(f.Data);
                Assert.Equal(packName, f.FileName);
                using var zip = new ZipArchive(f.Data, ZipArchiveMode.Read);
                var entry = zip.Entries.FirstOrDefault(e => e.Name == "manifest.json");
                Assert.NotNull(entry);

                using var es = entry.Open();
                StreamReader reader = new StreamReader(es);
                manifest = reader.ReadToEnd();

            }).Returns(Task.CompletedTask);

        var created = await _packBuildService.CreatePluginPack(pluginPack, build);
        
        Assert.NotNull(created);
        Assert.Equal(created.Version, build.Version);
        Assert.Equal(created.PluginId, pluginPack.PluginId);
        Assert.NotNull(created.Manifest);
        Assert.Equal(manifest, created.Manifest);
        Assert.NotNull(created.PackageUrl);
    }

    [Fact]
    public async Task ShouldCreateCleanUpBuild()
    {
        var pluginPack = new Plugin()
        {
            PluginId = "slb-pack",
            Name = "Test Plugin Pack",
            PluginType = WellKnownPluginTypes.PluginPack,
            Plugins = new[] { "slb-1", "slb-2" },
            Platforms = new[] { "drillops:1.0.0" }
        };

        var build = new Build()
        {
            Version = "1.0.0",
            ShortDescription = "This is a test",
        };

        _appStoreClientMock.Setup(m => m.UploadAsync(It.IsAny<FileParameter>(), It.IsAny<CancellationToken>()))
            .Throws<Exception>();

        await Assert.ThrowsAsync<Exception>(()=> _packBuildService.CreatePluginPack(pluginPack, build));

        _buildServiceMock.Verify(s => s.CreateBuildAsync(build, It.IsAny<CancellationToken>()), Times.Once());
        _buildServiceMock.Verify(s => s.DeleteBuildAsync(build.Id, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public void CreatePackageUrl()
    {
        var result= PluginPackBuildService.CreatePackageUrl("https://example.com", "plugin", "plugin-1.0.0.plx");
        Assert.Equal("https://example.com/plugin/plugin-1.0.0.plx", result);

        result = PluginPackBuildService.CreatePackageUrl("https://example.com/", "plugin", "plugin-1.0.0.plx");
        Assert.Equal("https://example.com/plugin/plugin-1.0.0.plx", result);

    }
}
