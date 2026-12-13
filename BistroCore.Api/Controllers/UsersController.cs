using System.Security.Claims;
using BistroCore.Api.DTOs;
using BistroCore.Api.Features.Users.Commands;
using BistroCore.Api.Features.Users.Queries;
using BistroCore.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BistroCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var user = await _mediator.Send(new GetUserByIdQuery(userId), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserProfileDto>> UpdateMe(UpdateProfileDto dto, CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var updated = await _mediator.Send(new UpdateUserProfileCommand(userId, dto), cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpGet]
    [Authorize(Roles = UserRole.Admin)]
    public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(users);
    }

    [HttpPatch("{id:guid}/role")]
    [Authorize(Roles = UserRole.Admin)]
    public async Task<ActionResult<UserProfileDto>> ChangeRole(Guid id, ChangeUserRoleDto dto, CancellationToken cancellationToken)
    {
        var (found, validRole, user) = await _mediator.Send(new ChangeUserRoleCommand(id, dto.Role), cancellationToken);
        if (!validRole)
        {
            return BadRequest("Unsupported role.");
        }

        return !found ? NotFound() : Ok(user);
    }

    [HttpPatch("{id:guid}/block")]
    [Authorize(Roles = UserRole.Admin)]
    public async Task<ActionResult<UserProfileDto>> SetBlock(Guid id, SetUserBlockDto dto, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new SetUserBlockCommand(id, dto.IsBlocked), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}
