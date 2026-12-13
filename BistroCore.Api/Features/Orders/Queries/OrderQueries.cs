using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Orders.Queries;

public record GetMyOrdersQuery(Guid UserId) : IRequest<IEnumerable<OrderDto>>;

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetMyOrdersQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .Where(o => o.UserId == request.UserId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}

public record GetAllOrdersQuery(OrderStatus? Status) : IRequest<IEnumerable<OrderDto>>;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, IEnumerable<OrderDto>>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetAllOrdersQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .AsQueryable();

        if (request.Status.HasValue)
        {
            query = query.Where(o => o.Status == request.Status.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }
}

public record GetOrderByIdQuery(int OrderId, Guid RequesterId, bool IsStaff) : IRequest<(bool Found, bool Forbidden, OrderDto? Order)>;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, (bool Found, bool Forbidden, OrderDto? Order)>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public GetOrderByIdQueryHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(bool Found, bool Forbidden, OrderDto? Order)> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
        {
            return (false, false, null);
        }

        if (!request.IsStaff && order.UserId != request.RequesterId)
        {
            return (true, true, null);
        }

        return (true, false, _mapper.Map<OrderDto>(order));
    }
}
