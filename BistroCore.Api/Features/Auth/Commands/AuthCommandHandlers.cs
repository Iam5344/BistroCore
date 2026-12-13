using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;
using BistroCore.Api.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, (bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>
{
    private readonly RestaurantDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public RegisterCommandHandler(RestaurantDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Dto.Email.Trim().ToLowerInvariant();
        if (await _context.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
        {
            return (false, "User with this email already exists.", 409, null);
        }

        var user = new User
        {
            FullName = request.Dto.FullName.Trim(),
            Email = normalizedEmail,
            Role = UserRole.Customer,
            DefaultAddress = request.Dto.DefaultAddress.Trim(),
            IsBlocked = false
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Dto.Password);

        var (accessToken, accessExpires) = _tokenService.CreateAccessToken(user);
        var (refreshToken, refreshExpires) = _tokenService.CreateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = refreshExpires;

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return (true, null, 201, new AuthTokensResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshExpires
        });
    }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, (bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>
{
    private readonly RestaurantDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public LoginCommandHandler(RestaurantDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Dto.Email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return (false, "Invalid email or password.", 401, null);
        }

        if (user.IsBlocked)
        {
            return (false, "Account is blocked.", 403, null);
        }

        var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Dto.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            return (false, "Invalid email or password.", 401, null);
        }

        var (accessToken, accessExpires) = _tokenService.CreateAccessToken(user);
        var (refreshToken, refreshExpires) = _tokenService.CreateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = refreshExpires;
        await _context.SaveChangesAsync(cancellationToken);

        return (true, null, 200, new AuthTokensResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshExpires
        });
    }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, (bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>
{
    private readonly RestaurantDbContext _context;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(RestaurantDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            u => u.RefreshToken == request.Dto.RefreshToken,
            cancellationToken);

        if (user is null || user.RefreshTokenExpiresAt is null || user.RefreshTokenExpiresAt <= DateTime.UtcNow)
        {
            return (false, "Invalid or expired refresh token.", 401, null);
        }

        if (user.IsBlocked)
        {
            return (false, "Account is blocked.", 403, null);
        }

        var (accessToken, accessExpires) = _tokenService.CreateAccessToken(user);
        var (refreshToken, refreshExpires) = _tokenService.CreateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = refreshExpires;
        await _context.SaveChangesAsync(cancellationToken);

        return (true, null, 200, new AuthTokensResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshExpires
        });
    }
}

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, bool>
{
    private readonly RestaurantDbContext _context;

    public LogoutCommandHandler(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            return false;
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiresAt = null;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
