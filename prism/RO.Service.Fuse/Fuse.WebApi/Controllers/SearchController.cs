using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api/search")]
    [ApiController]
    public class SearchController : ApiControllerBase
    {
        private readonly ISearchService _searchService;
        private readonly IMapper _mapper;

        public SearchController(ISearchService searchService, IMapper mapper)
        {
            _searchService = searchService;
            _mapper = mapper;
        }

        [HttpPost("builds")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> GetPluginSearch([FromBody] DTOs.PluginBuildSearchRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FreeText))
                return BadRequestProblemResult("invalid request");

            var builds = await _searchService.Search(request.FreeText, request.PlatformName, request.PlatformVersion, cancellationToken);

            return Ok(new PluginBuildSearchResponse() { Builds = builds });
        }
    }
}