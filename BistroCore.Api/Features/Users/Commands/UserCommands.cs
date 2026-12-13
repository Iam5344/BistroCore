using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Users.Commands;

public record UpdateUserProfileCommand(Guid UserId, UpdateProfileDto Dto) : IRequest<UserProfileDto?>;

public class UpdateUserProfileCommandValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.Dto.FullName).NotEmpty().MinimumLength(2).MaximumLength(120);
        RuleFor(x => x.Dto.DefaultAddress).NotEmpty().MinimumLength(3).MaximumLength(250);
    }
}

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, UserProfileDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public UpdateUserProfileCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserProfileDto?> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        user.FullName = request.Dto.FullName.Trim();
        user.DefaultAddress = request.Dto.DefaultAddress.Trim();
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserProfileDto>(user);
    }
}

public record ChangeUserRoleCommand(Guid UserId, string Role) : IRequest<(bool Found, bool ValidRole, UserProfileDto? User)>;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand, (bool Found, bool ValidRole, UserProfileDto? User)>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;
    private static readonly HashSet<string> ValidRoles = new()
    {
        UserRole.Customer,
        UserRole.Courier,
        UserRole.Cook,
        UserRole.Admin
    };

    public ChangeUserRoleCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(bool Found, bool ValidRole, UserProfileDto? User)> Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (!ValidRoles.Contains(request.Role))
        {
            return (true, false, null);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            return (false, true, null);
        }

        user.Role = request.Role;
        await _context.SaveChangesAsync(cancellationToken);

        return (true, true, _mapper.Map<UserProfileDto>(user));
    }
}

public record SetUserBlockCommand(Guid UserId, bool IsBlocked) : IRequest<UserProfileDto?>;

public class SetUserBlockCommandHandler : IRequestHandler<SetUserBlockCommand, UserProfileDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public SetUserBlockCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserProfileDto?> Handle(SetUserBlockCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            return null;
        }

        user.IsBlocked = request.IsBlocked;
        if (request.IsBlocked)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiresAt = null;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<UserProfileDto>(user);
    }
}
