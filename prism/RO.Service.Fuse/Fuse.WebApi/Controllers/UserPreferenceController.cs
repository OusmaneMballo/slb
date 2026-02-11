using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers
{
    [Route("api/userPreference")]
    [ApiController]
    public class UserPreferenceController : ApiControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IRepository<UserPreference> _repository;

        public UserPreferenceController(IRepository<UserPreference> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserPreference))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequestProblemResult($"{nameof(id)} can't be null");

            var pref = await _repository.Get(id);

            // create default profile for user if it doesn't exist
            if (pref == null)
            {
                pref = new UserPreference
                {
                    UserId = id,
                    Theme = "light",
                    FavoritePlugins = Array.Empty<string>(),
                    Role = ""
                };

                await Create(pref);
            }

            return Ok(pref);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserPreference))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> Create([FromBody] UserPreferenceCreate create)
        {
            if (create == null) return BadRequestProblemResult("request can't be null");
            // ReSharper disable once PossibleNullReferenceException
            if (string.IsNullOrEmpty(create.UserId)) return BadRequestProblemResult($"{nameof(create.UserId)} can not be null");

            if (await _repository.Exists(create.UserId))
                return BadRequestProblemResult("object already exists");

            var pref = _mapper.Map<UserPreference>(create);

            await Create(pref);

            return Ok(pref);
        }

        private Task Create(UserPreference userPreference)
        {
            userPreference.Id = userPreference.UserId; // ensure Id == UserId
            userPreference.CreatedDate = DateTime.UtcNow;

            return _repository.Create(userPreference);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserPreference))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
        public async Task<IActionResult> Update(string id, [FromBody] UserPreferenceEdit edit)
        {
            if (string.IsNullOrEmpty(id)) return BadRequestProblemResult($"{nameof(id)} can't be null");
            if (edit == null) return BadRequestProblemResult("request object can't be null");

            var pref = await _repository.Get(id);
            if (pref == null)
                return BadRequestProblemResult("object with that Id doesn't exist");

            pref = _mapper.Map(edit, pref);
            pref.ModifiedDate = DateTime.UtcNow;

            await _repository.Update(pref);

            return Ok(pref);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest($"{nameof(id)} can't be null");

            await _repository.Delete(id);

            return Ok();
        }
    }
}
