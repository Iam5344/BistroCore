using System.Security.Claims;
using BistroCore.Api.DTOs;
using BistroCore.Api.Features.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BistroCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokensResponseDto>> Register(RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        var (success, error, statusCode, data) = await _mediator.Send(new RegisterCommand(dto), cancellationToken);
        return success ? Created(string.Empty, data) : StatusCode(statusCode, error);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokensResponseDto>> Login(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var (success, error, statusCode, data) = await _mediator.Send(new LoginCommand(dto), cancellationToken);
        return success ? Ok(data) : StatusCode(statusCode, error);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthTokensResponseDto>> Refresh(RefreshTokenRequestDto dto, CancellationToken cancellationToken)
    {
        var (success, error, statusCode, data) = await _mediator.Send(new RefreshTokenCommand(dto), cancellationToken);
        return success ? Ok(data) : StatusCode(statusCode, error);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new LogoutCommand(userId), cancellationToken);
        return result ? NoContent() : NotFound();
    }
}
