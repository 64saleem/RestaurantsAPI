
using Application.DTO;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Restaurants.Queries.GetRestaurantById
{
    public class GetRestaurantByIdQueryHandler(IRestaurantRepository restaurantRepository,ILogger<GetRestaurantByIdQueryHandler> logger) :
        IRequestHandler<GetRestaurantByIdQuery, RestaurantDto>
    {
        public async Task<RestaurantDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Fetching restaurant...");
            var restaurant = await restaurantRepository.GetbyIdAsync(request.Id)??
                throw new NotFoundException($"Restaurant {request.Id} does not exist");

            var dto = RestaurantDto.FromEntity(restaurant)!; 
            return dto;
        }
    }
}
