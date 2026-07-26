using Application.DTO;
using Domain.Entities;

namespace Application.Services
{
    public interface IRestaurantService
    {
        Task<IEnumerable<Restaurant>> GetAllRestaurantsWithoutDtoAsync();
        Task<IEnumerable<RestaurantDto?>> GetAllRestaurantsAsync();
        Task<RestaurantDto> GetRestaurantAsync(int id);
        Task<int> AddRestaurantAsync(RestaurantDto restaurant);
        Task DeleteRestaurantAsync(int id);
        Task UpdateRestaurantAsync(int id, RestaurantDto restaurant);
    }
}