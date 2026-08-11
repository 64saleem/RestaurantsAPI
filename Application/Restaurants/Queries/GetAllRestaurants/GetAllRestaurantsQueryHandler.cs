
using Application.DTO;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantsQueryHandler(ILogger<GetAllRestaurantsQuery> logger, IRestaurantRepository restaurantRepository) :
        IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
    {
        public async Task<IEnumerable<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Fetching all restaurants...");
            var restaurants = await restaurantRepository.GetAllAsync();
            var dto = restaurants.Select(RestaurantDto.FromEntity);  
            return dto;
        }
    }
}
