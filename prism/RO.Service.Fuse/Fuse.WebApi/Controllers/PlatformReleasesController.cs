using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class PlatformReleasesController : ApiControllerBase
    {
        private readonly IReleaseService _releaseService;

        public PlatformReleasesController(IReleaseService releaseService)
        {
            _releaseService = releaseService;
        }

        [HttpGet("releases/by-platform/{pluginId}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PlatformPluginRelease))]
        public async Task<IActionResult> GetPluginReleases(string pluginId, CancellationToken cancellationToken = default)
            => Ok(await _releaseService.GetPluginReleasesViewAsync(pluginId, cancellationToken));
    }
}
