using Application.DTO;
using MediatR;

namespace Application.Dishes.Queries.GetDish
{
    public class GetDishByIdQuery(int restaurantId, int dishId):IRequest<DishDto>
    {
        public int RestaurantId { get; } = restaurantId;
        public int DishId { get;} = dishId;
    }
}
