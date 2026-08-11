using MediatR;

namespace Application.Dishes.Commands.Delete
{
    public class DeleteDishCommand(int restaurantId): IRequest
    {
        public int RestaurantId { get; } = restaurantId;
    }
}
