using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class BuildsController : ApiControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IBuildService _buildService;

        public BuildsController(IBuildService buildService, IMapper mapper)
        {
            _buildService = buildService;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all builds
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        [HttpGet("builds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        public IActionResult GetAll()
        {
            var builds = _buildService.GetBuilds();
            return Ok(builds);
        }

        /// <summary>
        /// Get all builds for plugin
        /// </summary>
        /// <param name="pluginId"></param>
        /// <returns></returns>
        [HttpGet("builds/{pluginId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> GetBuilds(string pluginId)
        {
            return string.IsNullOrEmpty(pluginId) ? BadRequestProblemResult("Invalid pluginId") : Ok(await _buildService.GetBuildsAsync(pluginId));
        }

        /// <summary>
        /// Get builds for plugin by status
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="buildType"><see cref="WellKnownBuildTypes"/></param>
        /// <returns></returns>
        [HttpGet("builds/{pluginId}/{buildType}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> GetBuildsByStatus(string pluginId, string buildType)
        {
            if (string.IsNullOrWhiteSpace(pluginId))
                return BadRequestProblemResult("Invalid pluginId");
            if (buildType != "Archived" && !_buildService.IsValidBuildType(buildType))
                return BadRequestProblemResult("Invalid buildType");

            var builds = buildType == "Archived" ? await _buildService.GetArchivedBuildsAsync(pluginId) : await _buildService.GetBuildsAsync(pluginId, buildType);

            return Ok(builds);
        }

        /// <summary>
        /// Get build by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("build/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequestProblemResult("id can't be null");

            var obj = await _buildService.GetBuildAsync(id, cancellationToken);
            if (obj == null)
                return NotFound("object doesn't exist");

            return Ok(obj);
        }

        /// <summary>
        /// Create a build
        /// </summary>
        /// <param name="create"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("build")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        //[Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Technical}")]
        public async Task<IActionResult> Create([FromBody] BuildCreate create, CancellationToken cancellationToken = default)
        {
            if (create == null) return BadRequestProblemResult("request can't be null");

            var build = _mapper.Map<Build>(create);
            var result = await _buildService.CreateBuildAsync(build, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Update the build
        /// </summary>
        /// <param name="id">build identifier</param>
        /// <param name="edit">build model</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("build/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> Update(string id, [FromBody] BuildEdit edit, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequestProblemResult($"{nameof(id)} can't be null");
            if (edit == null)
                return BadRequestProblemResult("request object can't be null");

            var build = await _buildService.GetBuildAsync(id, cancellationToken);
            if (build == null)
                return NotFound("object with that Id doesn't exist");

            build = await _buildService.UpdateBuildAsync(_mapper.Map(edit, build), cancellationToken);
            return Ok(build);
        }

        /// <summary>
        /// Promote build to production
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("build/{id}/production")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> PromoteToProduction(string id, CancellationToken cancellationToken = default)
        {
            var build = await _buildService.PromoteToProduction(id, cancellationToken);
            return Ok(build);
        }

        /// <summary>
        /// Update build type
        /// </summary>
        /// <param name="buildType"><see cref="WellKnownBuildTypes"/></param>
        /// <param name="ids">List of build ids</param>
        /// <returns></returns>
        [HttpPut("builds/{buildType}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> ChangeStatus(string buildType, [FromBody] string[] ids)
        {
            var updatedBuilds = await _buildService.ChangeBuildsType(ids, buildType);
            return Ok(updatedBuilds);
        }

        /// <summary>
        /// Archive or Restore builds/releases
        /// </summary>
        /// <param name="request"><see cref="ArchiveRestoreRequest"/></param>
        /// <returns></returns>
        [HttpPut("builds/archive-restore")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> ArchiveRestoreBuilds([FromBody] ArchiveRestoreRequest request)
        {
            if (request == null)
                return BadRequestProblemResult("request can't be null");
            if (request.ids == null || request.ids.Length == 0)
                return BadRequestProblemResult("ids can't be null or empty");

            var updatedBuilds = await _buildService.ArchiveRestoreBuilds(request.ids, request.isArchived);
            return Ok(updatedBuilds);
        }

        /// <summary>
        /// Submit build for review
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("build/{id}/submit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> SubmitForReview(string id, CancellationToken cancellationToken = default)
            => Ok(await _buildService.SubmitBuildForReviewAsync(id, cancellationToken));

        /// <summary>
        /// Reset build to initial state
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("build/{id}/reset")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}, {WellKnownUserRoles.Business}, {WellKnownUserRoles.Technical}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> ResetToInitialState(string id, CancellationToken cancellationToken = default)
            => Ok(await _buildService.ResetBuildAsync(id, cancellationToken));

        /// <summary>
        /// Add build approval
        /// </summary>
        /// <param name="buildId"></param>
        /// <param name="approval"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("build/{buildId}/approval")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Approval))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> AddApproval(string buildId, [FromBody] ApprovalCreate approval, CancellationToken cancellationToken = default)
        {
            if (approval == null)
                return BadRequestProblemResult($"{nameof(approval)} is missing");

            var newApproval = await _buildService.AddApprovalAsync(buildId, _mapper.Map<Approval>(approval), cancellationToken);
            return Ok(newApproval);
        }

        /// <summary>
        /// Revoke build approval
        /// </summary>
        /// <param name="buildId"></param>
        /// <param name="approvalId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete("build/{buildId}/approval/{approvalId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> RevokeApproval(string buildId, string approvalId, CancellationToken cancellationToken = default)
        {
            await _buildService.RevokeApprovalAsync(buildId, approvalId, cancellationToken);
            return Ok();
        }

        /// <summary>
        /// Delete the build
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete("build/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest($"{nameof(id)} can't be null");

            await _buildService.DeleteBuildAsync(id, cancellationToken);

            return Ok();
        }

        /// <summary>
        /// Get awaiting approval builds
        /// </summary>
        /// <param name="role"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("builds/{role}/awaiting-approval")]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PendingBuild[]))]
        public IActionResult GetAwaitingApprovalBuilds(string role, CancellationToken cancellationToken = default)
        {
            var builds = _buildService.GetAwaitingApprovalBuilds(role, cancellationToken);
            return Ok(_mapper.Map<PendingBuild[]>(builds));
        }

        /// <summary>
        /// Get hidden builds
        /// </summary>
        /// <param name="pluginId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("builds/hidden/{pluginId}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> GetBuildsHiddenFromStore(string pluginId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(pluginId))
                return BadRequestProblemResult("Invalid pluginId");

            var builds = await _buildService.GetBuildsHiddenToProductionAsync(pluginId, cancellationToken);
            return Ok(builds);
        }

        /// <summary>
        ///  Hide/Restore builds from/to production
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("builds/hide-from-store")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Build[]))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.QA}, {WellKnownUserRoles.Store}")]
        public async Task<IActionResult> HideAndUnhideBuildsFromStore([FromBody] HideBuildsRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null)
                return BadRequestProblemResult("request can't be null");
            if (request.BuildsId == null || request.BuildsId.Length == 0)
                return BadRequestProblemResult("Builds id can't be null or empty");

            var updatedBuilds = await _buildService.HideBuildsToProduction(request.BuildsId, request.isHidden, cancellationToken);
            return Ok(updatedBuilds);
        }
    }
}
