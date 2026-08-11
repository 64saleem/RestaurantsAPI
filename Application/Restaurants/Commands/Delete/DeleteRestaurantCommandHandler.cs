
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Restaurants.Commands.Delete
{
    public class DeleteRestaurantCommandHandler(IRestaurantRepository restaurantRepository,ILogger<DeleteRestaurantCommandHandler> logger) :
        IRequestHandler<DeleteRestaurantCommand>
    {
        public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Deleting restaurant...");

            var restaurant = await restaurantRepository.GetbyIdAsync(request.Id) ?? throw new NotFoundException($"Restaurant {request.Id} does not exist");
            await restaurantRepository.Delete(restaurant);
            logger.LogInformation("Restaurant deleted successfully.");
        }
    }
}
