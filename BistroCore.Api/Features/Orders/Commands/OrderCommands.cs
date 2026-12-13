using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Orders.Commands;

public record CreateOrderCommand(Guid UserId, CreateOrderDto Dto) : IRequest<(bool Success, string? Error, OrderDto? Order)>;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Dto.Items).NotEmpty();
        RuleForEach(x => x.Dto.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.DishId).GreaterThan(0);
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, 50);
        });
    }
}

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, (bool Success, string? Error, OrderDto? Order)>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public CreateOrderCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(bool Success, string? Error, OrderDto? Order)> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user is null)
        {
            return (false, "User not found.", null);
        }

        var address = string.IsNullOrWhiteSpace(request.Dto.DeliveryAddress)
            ? user.DefaultAddress
            : request.Dto.DeliveryAddress.Trim();

        if (string.IsNullOrWhiteSpace(address))
        {
            return (false, "Delivery address is required.", null);
        }

        var dishIds = request.Dto.Items.Select(i => i.DishId).Distinct().ToList();
        var dishes = await _context.Dishes
            .Where(d => dishIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        foreach (var item in request.Dto.Items)
        {
            if (!dishes.TryGetValue(item.DishId, out var dish))
            {
                return (false, $"Dish with ID {item.DishId} does not exist.", null);
            }

            if (!dish.IsAvailable)
            {
                return (false, $"Dish '{dish.Name}' is currently unavailable.", null);
            }
        }

        var order = new Order
        {
            UserId = user.Id,
            DeliveryAddress = address,
            Comment = request.Dto.Comment.Trim(),
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal subtotal = 0m;
        foreach (var item in request.Dto.Items)
        {
            var dish = dishes[item.DishId];
            subtotal += dish.Price * item.Quantity;
            order.Items.Add(new OrderItem
            {
                DishId = dish.Id,
                Quantity = item.Quantity,
                UnitPrice = dish.Price
            });
        }

        var deliveryFee = subtotal >= 30m ? 0m : 4.50m;
        order.Subtotal = subtotal;
        order.DeliveryFee = deliveryFee;
        order.TotalPrice = subtotal + deliveryFee;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .FirstAsync(o => o.Id == order.Id, cancellationToken);

        return (true, null, _mapper.Map<OrderDto>(created));
    }
}

public record UpdateOrderStatusCommand(int OrderId, OrderStatus Status) : IRequest<OrderDto?>;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, OrderDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public UpdateOrderStatusCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<OrderDto?> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
        {
            return null;
        }

        order.Status = request.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<OrderDto>(order);
    }
}

public record CancelOrderCommand(int OrderId, Guid RequesterId, bool IsAdmin) : IRequest<(bool Found, bool Forbidden, string? Error, OrderDto? Order)>;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, (bool Found, bool Forbidden, string? Error, OrderDto? Order)>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public CancelOrderCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<(bool Found, bool Forbidden, string? Error, OrderDto? Order)> Handle(
        CancelOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Dish)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
        {
            return (false, false, null, null);
        }

        if (!request.IsAdmin && order.UserId != request.RequesterId)
        {
            return (true, true, null, null);
        }

        if (!request.IsAdmin && order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
        {
            return (true, false, "Order can no longer be cancelled by customer.", null);
        }

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return (true, false, null, _mapper.Map<OrderDto>(order));
    }
}
