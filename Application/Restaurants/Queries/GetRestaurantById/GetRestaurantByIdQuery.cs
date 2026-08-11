
using Application.DTO;
using MediatR;

namespace Application.Restaurants.Queries.GetRestaurantById
{
    public class GetRestaurantByIdQuery:IRequest<RestaurantDto>
    {
        public int Id { get; set; }
    }
}
