using AutoMapper;
using Microsoft.AspNetCore.Mvc;

using Moq;
using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.Controllers;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class PluginPackBuildControllerTests
{
    private readonly Mock<IPluginPackBuildService> _mockPluginPackBuildService;
    private readonly Mock<IPluginService> _mockPluginService;
    private readonly IMapper _mapper;
    private readonly PluginPackBuildController _controller;

    public PluginPackBuildControllerTests()
    {
        _mockPluginPackBuildService = new Mock<IPluginPackBuildService>();
        _mockPluginService = new Mock<IPluginService>();
        _mapper = FuseMappingProfile.Initialize(); // use direct object to detect mapping errors

        _controller = new PluginPackBuildController(
            _mockPluginPackBuildService.Object,
            _mockPluginService.Object,
            _mapper);
    }

    [Fact(Skip = "need to fix Mock issue with DB Entity")]
    public async Task CreateBuild_HappyPath()
    {
        var buildCreateModel = new PluginPackBuildCreate()
        {
            Version = "1.0.0",
            ShortDescription = "version 1",
        };
        string pluginId = "12345";
        var plugin = new WebApi.Models.Plugin()
        {
            PluginId = pluginId
        };

        var build = new Build()
        {
            Name = "1.0.0",
            ShortDescription = "version 1",
        };

        _mockPluginService.Setup(x => x.GetPluginPackAsync(pluginId, CancellationToken.None))
            .ReturnsAsync(plugin);
        _mockPluginPackBuildService.Setup(x => x.CreatePluginPack(plugin, build, CancellationToken.None))
            .ReturnsAsync(build);

        var result = await _controller.CreateBuild(pluginId, buildCreateModel, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        var okResult = result as OkObjectResult;
        Assert.Equal(build, okResult.Value);
    }

    [Fact]
    public async Task CreateBuild_InvalidPluginId()
    {
        string pluginId = null;
        var buildCreateModel = new PluginPackBuildCreate();

        var result = await _controller.CreateBuild(pluginId, buildCreateModel, CancellationToken.None);

        Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, (result as ObjectResult)?.StatusCode);
    }

    [Fact]
    public async Task CreateBuild_NullBuildCreateModel_ReturnsBadRequest()
    {
        const string pluginId = "12345";
        PluginPackBuildCreate buildCreateModel = null;

        var result = await _controller.CreateBuild(pluginId, buildCreateModel, CancellationToken.None);

        Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, (result as ObjectResult)?.StatusCode);
    }

    [Fact]
    public async Task CreateBuild_PluginNotFound()
    {
        const string pluginId = "12345";
        var buildCreateModel = new PluginPackBuildCreate();

        _mockPluginService.Setup(x => x.GetPluginPackAsync(pluginId, CancellationToken.None))
            .ReturnsAsync((WebApi.Models.Plugin)null);

        var result = await _controller.CreateBuild(pluginId, buildCreateModel, CancellationToken.None);

        Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, (result as ObjectResult)?.StatusCode);
    }
}
