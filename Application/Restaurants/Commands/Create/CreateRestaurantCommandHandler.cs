using Domain.Entities;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Application.Restaurants.Commands.Create
{
    public class CreateRestaurantCommandHandler(ILogger<CreateRestaurantCommand> logger, IRestaurantRepository restaurantRepository) : 
        IRequestHandler<CreateRestaurantCommand, int>
    {
        public async Task<int> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Creating restaurant...");
            var restaurant = new Restaurant
            {
                Name = request.Name,
                Description = request.Description,
                Category = request.Category,
                HasDelivery = request.HasDelivery,
                Address = new Address
                {
                    Street = request.Street,
                    City = request.City,
                    State = request.State
                }
            };
            var restaurantId = await restaurantRepository.Create(restaurant);
            return restaurantId;
        }
    }
}
