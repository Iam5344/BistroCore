using AutoMapper;
using BistroCore.Api.Data;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Features.Dishes.Commands;

public record CreateDishCommand(CreateDishDto Dto) : IRequest<DishDto>;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        RuleFor(x => x.Dto.Name).NotEmpty().MinimumLength(2).MaximumLength(120);
        RuleFor(x => x.Dto.Category).NotEmpty().MinimumLength(2).MaximumLength(60);
        RuleFor(x => x.Dto.Description).MaximumLength(600);
        RuleFor(x => x.Dto.Price).GreaterThan(0);
        RuleFor(x => x.Dto.PrepTimeMinutes).InclusiveBetween(1, 240);
    }
}

public class CreateDishCommandHandler : IRequestHandler<CreateDishCommand, DishDto>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public CreateDishCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DishDto> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        var dish = _mapper.Map<Dish>(request.Dto);
        _context.Dishes.Add(dish);
        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<DishDto>(dish);
    }
}

public record UpdateDishCommand(int Id, UpdateDishDto Dto) : IRequest<DishDto?>;

public class UpdateDishCommandValidator : AbstractValidator<UpdateDishCommand>
{
    public UpdateDishCommandValidator()
    {
        RuleFor(x => x.Dto.Name).NotEmpty().MinimumLength(2).MaximumLength(120);
        RuleFor(x => x.Dto.Category).NotEmpty().MinimumLength(2).MaximumLength(60);
        RuleFor(x => x.Dto.Description).MaximumLength(600);
        RuleFor(x => x.Dto.Price).GreaterThan(0);
        RuleFor(x => x.Dto.PrepTimeMinutes).InclusiveBetween(1, 240);
    }
}

public class UpdateDishCommandHandler : IRequestHandler<UpdateDishCommand, DishDto?>
{
    private readonly RestaurantDbContext _context;
    private readonly IMapper _mapper;

    public UpdateDishCommandHandler(RestaurantDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DishDto?> Handle(UpdateDishCommand request, CancellationToken cancellationToken)
    {
        var dish = await _context.Dishes.FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);
        if (dish is null)
        {
            return null;
        }

        _mapper.Map(request.Dto, dish);
        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<DishDto>(dish);
    }
}

public record DeleteDishCommand(int Id) : IRequest<bool>;

public class DeleteDishCommandHandler : IRequestHandler<DeleteDishCommand, bool>
{
    private readonly RestaurantDbContext _context;

    public DeleteDishCommandHandler(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteDishCommand request, CancellationToken cancellationToken)
    {
        var dish = await _context.Dishes.FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);
        if (dish is null)
        {
            return false;
        }

        _context.Dishes.Remove(dish);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
