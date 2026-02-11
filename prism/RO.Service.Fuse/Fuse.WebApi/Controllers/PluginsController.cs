using AutoMapper;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers;

[Route("api")]
[ApiController]
public partial class PluginsController : ApiControllerBase
{
    private readonly IPluginService _pluginService;
    private readonly IMapper _mapper;

    public PluginsController(IPluginService pluginService, IMapper mapper)
    {
        _pluginService = pluginService;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all available plugins 
    /// </summary>
    /// <returns></returns>
    [HttpGet("plugins")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.PluginRegistration[]))]
    public IActionResult GetAllPlugins()
    {
        var all = _pluginService.GetPlugins();
        return Ok(_mapper.Map<DTOs.PluginRegistration[]>(all));
    }

    /// <summary>
    /// Get plugin details
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("plugin/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.Plugin))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetPlugin(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequestProblemResult("id can't be null");

        var plugin = await _pluginService.GetPluginAsync(id, cancellationToken);
        if (plugin == null)
            return NotFound();

        return Ok(_mapper.Map<DTOs.Plugin>(plugin));
    }

    /// <summary>
    /// Create a plugin
    /// </summary>
    /// <param name="model"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("plugin")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.Plugin))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> CreatePlugin([FromBody] DTOs.PluginRegistrationCreate model, CancellationToken cancellationToken = default)
    {
        if (model == null)
            return BadRequestProblemResult("request can't be null");

        var plugin = await _pluginService.CreatePluginAsync(_mapper.Map<Plugin>(model), cancellationToken);
        return Ok(_mapper.Map<DTOs.Plugin>(plugin));
    }

    /// <summary>
    /// Update the plugin
    /// </summary>
    /// <param name="id">plugin identifier</param>
    /// <param name="model">update model</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut("plugin/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.Plugin))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> UpdatePlugin(string id, [FromBody] DTOs.PluginRegistrationEdit model, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequestProblemResult($"{nameof(id)} can't be null");
        if (model == null)
            return BadRequestProblemResult("request object can't be null");

        var plugin = await _pluginService.GetPluginAsync(id, cancellationToken);
        if (plugin == null)
            return NotFound();

        if (plugin.Status != WellKnownPluginRegistrationStatus.New)
            return BadRequestProblemResult($"Plugin can be update only in {WellKnownPluginRegistrationStatus.New} status");

        plugin = _mapper.Map(model, plugin);
        await _pluginService.UpdatePluginAsync(plugin, cancellationToken: cancellationToken);
        return Ok(_mapper.Map<DTOs.Plugin>(plugin));
    }

    /// <summary>
    /// Reset plugin to initial state
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut("pluginPack/{id}/reset")]
    [HttpPut("plugin/{id}/reset")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.Plugin))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}")]
    public async Task<IActionResult> ResetToInitialState(string id, CancellationToken cancellationToken = default)
        => Ok(_mapper.Map<DTOs.Plugin>(await _pluginService.ResetPluginAsync(id, cancellationToken)));

    /// <summary>
    /// Submit plugin for review
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut("pluginPack/{id}/submit")]
    [HttpPut("plugin/{id}/submit")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DTOs.Plugin))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> SubmitForReview(string id, CancellationToken cancellationToken = default)
        => Ok(_mapper.Map<DTOs.Plugin>(await _pluginService.SubmitPluginForReviewAsync(id, cancellationToken)));

    /// <summary>
    /// Delete plugin or plugin pack
    /// </summary>
    /// <param name="id">plugin identifier</param>
    /// <returns></returns>
    [HttpDelete("pluginPack/{id}")]
    [HttpDelete("plugin/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Business}")]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrEmpty(id))
            return BadRequestProblemResult($"{nameof(id)} can't be null");

        await _pluginService.DeletePluginAsync(id);

        return Ok();
    }

    /// <summary>
    /// Add comment to the plugin
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="comment"></param>
    /// <returns></returns>
    [HttpPost("pluginPack/{pluginId}/comment")]
    [HttpPost("plugin/{pluginId}/comment")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Comment))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}")]
    public async Task<IActionResult> AddComment(string pluginId, [FromBody] string comment)
        => Ok(await _pluginService.AddCommentAsync(pluginId, comment));

    /// <summary>
    /// Add approval to the plugin
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="approval"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("pluginPack/{pluginId}/approval")]
    [HttpPost("plugin/{pluginId}/approval")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Approval))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}")]
    public async Task<IActionResult> AddApproval(string pluginId, [FromBody] DTOs.ApprovalCreate approval, CancellationToken cancellationToken = default)
    {
        if (approval == null)
            return BadRequestProblemResult($"{nameof(approval)} is missing");

        var newApproval = await _pluginService.AddApprovalAsync(pluginId, _mapper.Map(approval, new Approval()), cancellationToken);
        return Ok(newApproval);
    }

    /// <summary>
    /// Revoke plugin approval
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="approvalId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpDelete("pluginPack/{pluginId}/approval/{approvalId}")]
    [HttpDelete("plugin/{pluginId}/approval/{approvalId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}")]
    public async Task<IActionResult> RevokeApproval(string pluginId, string approvalId, CancellationToken cancellationToken = default)
    {
        await _pluginService.RevokeApprovalAsync(pluginId, approvalId, cancellationToken);
        return Ok();
    }
}
