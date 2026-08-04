using AutoMapper;
using Domain.Entities;

namespace Application.DTO
{
    public class DishProfile : Profile
    {
        public DishProfile()
        {
            CreateMap<Dish, DishDto>().ReverseMap();
        }
    }
}
