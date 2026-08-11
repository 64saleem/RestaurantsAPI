using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dishes.Commands.Delete
{
    public class DeleteDishCommandHandler(IRestaurantRepository restaurantRepository,IDishRepository dishRepository,ILogger<DeleteDishCommandHandler> logger)
        : IRequestHandler<DeleteDishCommand>
    {
        public async Task Handle(DeleteDishCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Deleting Dishes for the restaurant with id {RestaurantId}", request.RestaurantId);

            var restaurant = await restaurantRepository.GetbyIdAsync(request.RestaurantId) ?? throw new NotFoundException($"Restaurant {request.RestaurantId} does not exist");
            var dishes = restaurant.Dishes;
            await dishRepository.Delete(dishes);
        }
    }
}
