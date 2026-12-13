using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Users.Queries;

public record GetAllUsersQuery : IRequest<IEnumerable<UserProfileDto>>;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserProfileDto>>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetAllUsersQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UserProfileDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<UserProfileDto>>(users);
    }
}

public record GetUserByIdQuery(Guid UserId) : IRequest<UserProfileDto?>;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserProfileDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetUserByIdQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserProfileDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        return user is null ? null : _mapper.Map<UserProfileDto>(user);
    }
}
