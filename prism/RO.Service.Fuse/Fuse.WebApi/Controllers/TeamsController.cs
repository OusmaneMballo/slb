using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class TeamsController : ApiControllerBase
    {
        private readonly IPluginService _pluginService;

        public TeamsController(
            IPluginService pluginService)
        {
            _pluginService = pluginService ?? throw new ArgumentNullException(nameof(pluginService));
        }

        [HttpGet("team/{pluginId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeamMember[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByPluginId(string pluginId, CancellationToken cancellationToken = default)
        {
            var plugin = await _pluginService.GetPluginAsync(pluginId, cancellationToken);
            if (plugin == null)
                return NotFound();

            return Ok(plugin.Team ?? new List<TeamMember>(0));
        }

        [HttpPost("team/{pluginId}/member")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeamMember[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
        public async Task<IActionResult> UpsertMember(string pluginId, TeamMember member, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(pluginId) || member == null)
                return BadRequestProblemResult($"{nameof(pluginId)} or {nameof(member)} are required");
            var teamMembres = await _pluginService.AddTeamMember(pluginId, member, cancellationToken);

            return Ok(teamMembres);
        }

        [HttpPut("team/{pluginId}/notifications")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeamMember[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TeamMember[]>> NotificationSubscription(NotificationSubscriptionDto NotificationSubcription, CancellationToken cancellationToken = default)
        {
            if (NotificationSubcription == null)
                return BadRequestProblemResult($"{nameof(NotificationSubcription)} are required");

            var teamMembers = await _pluginService.SubscribeToPluginNotification(NotificationSubcription.PluginId, NotificationSubcription.UserId, NotificationSubcription.subsciption, cancellationToken);
            return Ok(teamMembers);
        }

        [HttpDelete("team/{pluginId}/member/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TeamMember[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
        public async Task<IActionResult> RemoveMember(string pluginId, string userId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(pluginId) || string.IsNullOrWhiteSpace(userId))
                return BadRequestProblemResult($"{nameof(pluginId)} or {nameof(userId)} are required");

            var teamMember = await _pluginService.DeleteTeamMember(pluginId, userId, cancellationToken);

            return Ok(teamMember);
        }

        
    }
}
