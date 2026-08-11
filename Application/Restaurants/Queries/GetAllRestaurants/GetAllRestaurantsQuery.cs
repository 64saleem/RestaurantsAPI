
using Application.DTO;
using MediatR;

namespace Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantsQuery:IRequest<IEnumerable<RestaurantDto>>
    {
    }
}
