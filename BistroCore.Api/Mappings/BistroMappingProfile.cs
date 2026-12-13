using AutoMapper;
using BistroCore.Api.DTOs;
using BistroCore.Api.Models;

namespace BistroCore.Api.Mappings;

public class BistroMappingProfile : Profile
{
    public BistroMappingProfile()
    {
        CreateMap<User, UserProfileDto>();

        CreateMap<Dish, DishDto>();
        CreateMap<CreateDishDto, Dish>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Description, opt => opt.MapFrom(s => s.Description.Trim()))
            .ForMember(d => d.Category, opt => opt.MapFrom(s => s.Category.Trim()));
        CreateMap<UpdateDishDto, Dish>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Description, opt => opt.MapFrom(s => s.Description.Trim()))
            .ForMember(d => d.Category, opt => opt.MapFrom(s => s.Category.Trim()));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.DishName, opt => opt.MapFrom(s => s.Dish != null ? s.Dish.Name : string.Empty))
            .ForMember(d => d.LineTotal, opt => opt.MapFrom(s => s.UnitPrice * s.Quantity));

        CreateMap<Order, OrderDto>()
            .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.User != null ? s.User.FullName : string.Empty));
    }
}
