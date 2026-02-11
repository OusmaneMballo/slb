using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plugin = Slb.Prism.RO.Service.Fuse.WebApi.Models.Plugin;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers;

public partial class PluginsController : ApiControllerBase
{
    /// <summary>
    /// Get all plugin packs
    /// </summary>
    /// <returns></returns>
    [HttpGet("pluginPacks")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.PluginRegistration[]))]
    public IActionResult GetAllPluginPacks()
    {
        var all = _pluginService.GetPluginPacks();
        return Ok(_mapper.Map<DTOs.PluginRegistration[]>(all));
    }

    /// <summary>
    /// Get plugin pack details
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("pluginPack/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.PluginPack))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetPluginPack(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequestProblemResult($"{nameof(id)} can't be null");

        var plugin = await _pluginService.GetPluginPackAsync(id, cancellationToken);
        if (plugin == null)
            return NotFound();

        return Ok(_mapper.Map<DTOs.PluginPack>(plugin));
    }

    /// <summary>
    /// Create a plugin pack
    /// </summary>
    /// <param name="model"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("pluginPack")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.PluginPack))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreatePluginPack([FromBody] DTOs.PluginPackRegistrationCreate model, CancellationToken cancellationToken = default)
    {
        if (model == null)
            return BadRequestProblemResult("request can't be null");

        var plugin = await _pluginService.CreatePluginAsync(_mapper.Map<Plugin>(model), cancellationToken);
        return Ok(_mapper.Map<DTOs.PluginPack>(plugin));
    }

    /// <summary>
    /// Update the plugin pack
    /// </summary>
    /// <param name="id">plugin identifier</param>
    /// <param name="model">update model</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut("pluginPack/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.PluginPack))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> UpdatePlugin(string id, [FromBody] DTOs.PluginPackRegistrationEdit model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequestProblemResult($"{nameof(id)} can't be null");
        if (model == null)
            return BadRequestProblemResult("request object can't be null");

        var plugin = await _pluginService.GetPluginPackAsync(id, cancellationToken);
        if (plugin == null)
            return NotFound();

        if (plugin.Status != WellKnownPluginRegistrationStatus.New)
            return BadRequestProblemResult($"Plugin can be update only in {WellKnownPluginRegistrationStatus.New} status");

        plugin = _mapper.Map(model, plugin);
        await _pluginService.UpdatePluginAsync(plugin, cancellationToken: cancellationToken);
        return Ok(_mapper.Map<DTOs.PluginPack>(plugin));
    }
}
