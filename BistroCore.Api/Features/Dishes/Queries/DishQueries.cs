using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Dishes.Queries;

public record GetAllDishesQuery(string? Category, bool OnlyAvailable) : IRequest<IEnumerable<DishDto>>;

public class GetAllDishesQueryHandler : IRequestHandler<GetAllDishesQuery, IEnumerable<DishDto>>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetAllDishesQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DishDto>> Handle(GetAllDishesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Dishes.AsNoTracking().AsQueryable();

        if (request.OnlyAvailable)
        {
            query = query.Where(d => d.IsAvailable);
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            var cat = request.Category.Trim().ToLower();
            query = query.Where(d => d.Category.ToLower() == cat);
        }

        var dishes = await query
            .OrderBy(d => d.Category)
            .ThenBy(d => d.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<DishDto>>(dishes);
    }
}

public record GetDishByIdQuery(int Id) : IRequest<DishDto?>;

public class GetDishByIdQueryHandler : IRequestHandler<GetDishByIdQuery, DishDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetDishByIdQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DishDto?> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        var dish = await _context.Dishes
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        return dish is null ? null : _mapper.Map<DishDto>(dish);
    }
}
