using Application.DTO;
using Domain.Entities;

namespace Application.Services
{
    public interface IDishService
    {

        Task<IEnumerable<DishDto>> GetDishesAsync(int restaurantId);
        Task<DishDto> GetDishAsync(int restaurantId, int dishId);
        Task<List<DishDto>> AddDishesAsync(int restaurantId, List<DishDto> dish);
        Task<DishDto> AddDishAsync(int restaurantId, DishDto dish);
        Task DeleteDishAync(int restaurantId);
    }
}
