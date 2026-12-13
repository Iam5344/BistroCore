using System.Security.Claims;
using BistroCore.Api.DTOs;
using BistroCore.Api.Features.Orders.Commands;
using BistroCore.Api.Features.Orders.Queries;
using BistroCore.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BistroCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var orders = await _mediator.Send(new GetMyOrdersQuery(userId), cancellationToken);
        return Ok(orders);
    }

    [HttpGet]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Cook},{UserRole.Courier}")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll(
        [FromQuery] OrderStatus? status,
        CancellationToken cancellationToken = default)
    {
        var orders = await _mediator.Send(new GetAllOrdersQuery(status), cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirstValue(ClaimTypes.Role);
        var isStaff = role is UserRole.Admin or UserRole.Cook or UserRole.Courier;

        var (found, forbidden, order) = await _mediator.Send(new GetOrderByIdQuery(id, userId, isStaff), cancellationToken);
        if (!found)
        {
            return NotFound();
        }

        return forbidden ? Forbid() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto, CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var (success, error, order) = await _mediator.Send(new CreateOrderCommand(userId, dto), cancellationToken);
        return success
            ? CreatedAtAction(nameof(GetById), new { id = order!.Id }, order)
            : BadRequest(error);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Cook},{UserRole.Courier}")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, UpdateOrderStatusDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateOrderStatusCommand(id, dto.Status), cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id, CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var isAdmin = User.FindFirstValue(ClaimTypes.Role) == UserRole.Admin;

        var (found, forbidden, error, order) = await _mediator.Send(new CancelOrderCommand(id, userId, isAdmin), cancellationToken);
        if (!found)
        {
            return NotFound();
        }

        if (forbidden)
        {
            return Forbid();
        }

        return error is not null ? BadRequest(error) : Ok(order);
    }
}
