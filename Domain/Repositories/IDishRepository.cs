using Domain.Entities;

namespace Domain.Repositories
{
    public interface IDishRepository
    {
        Task<List<Dish>> Create(List<Dish> dishes);

        Task<Dish> Create(Dish dish);

        Task Delete(IEnumerable<Dish> dishes);
    }
}
