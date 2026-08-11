
using Application.DTO;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Restaurants.Commands.Update
{
    public class UpdateRestaurantCommandHandler(IRestaurantRepository restaurantRepository,ILogger<UpdateRestaurantCommandHandler> logger) :
        IRequestHandler<UpdateRestaurantCommand>
    {
        public async Task Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Updating restaurant...");

            var restaurant = await restaurantRepository.GetbyIdAsync(request.Id) ?? throw new NotFoundException($"Restaurant {request.Id} does not exist");

            restaurant.Name = request.Name;
            restaurant.Description = request.Description;
            restaurant.Category = request.Category;
            restaurant.HasDelivery = request.HasDelivery;
            restaurant.Address = new Address
            {
                Street = request.Street,
                City = request.City,
                State = request.State
            };
            await restaurantRepository.SaveChangesAsync();
        }
    }
}
