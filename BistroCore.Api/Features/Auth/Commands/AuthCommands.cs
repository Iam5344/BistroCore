using BistroCore.Api.DTOs;
using FluentValidation;
using MediatR;

namespace BistroCore.Api.Features.Auth.Commands;

public record RegisterCommand(RegisterRequestDto Dto) : IRequest<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Dto.FullName).NotEmpty().MinimumLength(2).MaximumLength(120);
        RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress().MaximumLength(160);
        RuleFor(x => x.Dto.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(x => x.Dto.DefaultAddress).MaximumLength(250);
    }
}

public record LoginCommand(LoginRequestDto Dto) : IRequest<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Dto.Password).NotEmpty();
    }
}

public record RefreshTokenCommand(RefreshTokenRequestDto Dto) : IRequest<(bool Success, string? Error, int StatusCode, AuthTokensResponseDto? Data)>;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.Dto.RefreshToken).NotEmpty();
    }
}

public record LogoutCommand(Guid UserId) : IRequest<bool>;
