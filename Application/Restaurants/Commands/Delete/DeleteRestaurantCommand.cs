using MediatR;

namespace Application.Restaurants.Commands.Delete
{
    public class DeleteRestaurantCommand(int id) : IRequest
    {
        public int Id = id;
    }
}
