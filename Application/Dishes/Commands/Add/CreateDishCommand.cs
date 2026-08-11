using Application.DTO;
using MediatR;

namespace Application.Dishes.Commands.Add
{
    public class CreateDishCommand(int restaurantID, List<DishDto> dishes):IRequest<IEnumerable<DishDto>>
    {
        public int RestaurantID { get; } = restaurantID;

        public List<DishDto> Dishes { get; } = dishes;
    }
}
