using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers;

[Route("api")]
public class PluginPackBuildController : ApiControllerBase
{
    private readonly IPluginPackBuildService _pluginPackBuildService;
    private readonly IPluginService _pluginService;
    private readonly IMapper _mapper;

    public PluginPackBuildController(
        IPluginPackBuildService pluginPackBuildService, 
        IPluginService pluginService, 
        IMapper mapper)
    {
        _pluginPackBuildService = pluginPackBuildService ?? throw new ArgumentNullException(nameof(pluginPackBuildService));
        _pluginService = pluginService ?? throw new ArgumentNullException(nameof(pluginService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Create plugin pack build
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="buildCreateModel"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("pluginPack/{pluginId}/build")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> CreateBuild(string pluginId, [FromBody] PluginPackBuildCreate buildCreateModel, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(pluginId))
            return BadRequestProblemResult($"{nameof(pluginId)} is missing");
        if (buildCreateModel == null)
            return BadRequestProblemResult($"payload can't be null");

        var plugin = await _pluginService.GetPluginPackAsync(pluginId, cancellationToken);
        if (plugin == null)
            return BadRequestProblemResult($"Plugin pack with id = '{pluginId}' was not found");

        var details= _mapper.Map<Build>(buildCreateModel);
        var build = await _pluginPackBuildService.CreatePluginPack(plugin, details, cancellationToken);
        return Ok(build);
    }
}
