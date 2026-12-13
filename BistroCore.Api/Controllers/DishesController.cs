using BistroCore.Api.DTOs;
using BistroCore.Api.Features.Dishes.Commands;
using BistroCore.Api.Features.Dishes.Queries;
using BistroCore.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BistroCore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DishesController : ControllerBase
{
    private readonly IMediator _mediator;

    public DishesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] bool onlyAvailable = true,
        CancellationToken cancellationToken = default)
    {
        var dishes = await _mediator.Send(new GetAllDishesQuery(category, onlyAvailable), cancellationToken);
        return Ok(dishes);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<DishDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var dish = await _mediator.Send(new GetDishByIdQuery(id), cancellationToken);
        return dish is null ? NotFound() : Ok(dish);
    }

    [HttpPost]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Cook}")]
    public async Task<ActionResult<DishDto>> Create(CreateDishDto dto, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateDishCommand(dto), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{UserRole.Admin},{UserRole.Cook}")]
    public async Task<ActionResult<DishDto>> Update(int id, UpdateDishDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateDishCommand(id, dto), cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRole.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteDishCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
