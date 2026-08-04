using AutoMapper;
using Domain.Entities;
using System.IO.Compression;

namespace Application.DTO
{
    public class RestaurantProfile: Profile
    {
        public RestaurantProfile()
        {
            CreateMap<Restaurant, RestaurantDto>()
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.City))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.Address == null ? null : src.Address.State))
                .ForMember(dest => dest.Dishes, opt => opt.MapFrom(src => src.Dishes == null ? null : src.Dishes))
                .ReverseMap().ForMember(src => src.Id, opt => opt.Ignore())
                .ForMember(src => src.Address, opt => opt.MapFrom(
                    dest => new Address
                    {
                        Street = dest.Street,
                        City = dest.City,
                        State = dest.State
                    }));

        }
    }
}
