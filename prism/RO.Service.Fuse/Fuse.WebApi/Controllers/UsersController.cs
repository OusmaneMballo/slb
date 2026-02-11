using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.DTOs;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers;

[Route("api/users")]
[ApiController]
public class UsersController : ApiControllerBase
{
    private readonly IUserInfoService _userInfoService;
    private readonly INotificationService _notificationService;

    public UsersController(
        IUserInfoService usersService,
        INotificationService notificationService)
    {
        _userInfoService = usersService ?? throw new ArgumentNullException(nameof(usersService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    }

    [HttpGet()]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<UserInfo>))]
    public IActionResult GetAll(CancellationToken cancellationToken = default)
    {
        var users = _userInfoService.GetAll(cancellationToken);
        return Ok(users);
    }

    [HttpPost()]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserInfo))]
    [Authorize(Roles = WellKnownUserRoles.Admin)]
    public async Task<IActionResult> AddUser([FromBody] UserInfo user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user?.Email))
            return BadRequestProblemResult($"{nameof(user.Email)} can not be null or empty.");
        if (user.Roles?.Any() != true)
            return BadRequestProblemResult($"{nameof(user.Roles)} are missing.");
        var invalid = user.Roles.Where(r => !WellKnownUserRoles.IsRoleValid(r));
        if (invalid.Any())
            return BadRequestProblemResult($"Invalid role(s): {string.Join(',', invalid)}.");
        var result = await _userInfoService.AddUser(user, cancellationToken);
        return Ok(result);
    }

    [HttpPut()]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserInfo))]
    [Authorize(Roles = WellKnownUserRoles.Admin)]
    public async Task<IActionResult> UpdateUser([FromBody] UserInfo user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user?.Email))
            return BadRequestProblemResult($"{nameof(user.Email)} can not be null or empty.");
        if (user.Roles?.Any() != true)
            return BadRequestProblemResult($"{nameof(user.Roles)} are missing.");
        var invalid = user.Roles.Where(r => !WellKnownUserRoles.IsRoleValid(r));
        if (invalid.Any())
            return BadRequestProblemResult($"Invalid role(s): {string.Join(',', invalid)}.");
        var result = await _userInfoService.UpdateUser(user, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{email}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = WellKnownUserRoles.Admin)]
    public async Task<IActionResult> DeleteUser(string email, CancellationToken cancellationToken = default)
    {
        await _userInfoService.DeleteUser(email, cancellationToken);
        return NoContent();
    }

    [HttpGet("current")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserInfo))]
    public async Task<IActionResult> Get()
    {
        UserInfo user = await _userInfoService.GetCurrentUser();
        return Ok(user);
    }

    [HttpPost("requestAccess")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestAccess([FromBody] RequestAccessDto requestAccess, CancellationToken cancellationToken = default)
    {
        if (requestAccess?.Roles == null)
            return BadRequestProblemResult($"{nameof(requestAccess.Roles)} can not be null or empty.");

        var user = GetCurrentUser();
        await _notificationService.SendRequestAccess(user, requestAccess.Roles);
        return NoContent();
    }
}
