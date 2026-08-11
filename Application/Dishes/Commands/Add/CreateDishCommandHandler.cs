using Application.DTO;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Infrastructure.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dishes.Commands.Add
{
    public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger, IRestaurantRepository restaurantRepository, IDishRepository dishRepository) :
        IRequestHandler<CreateDishCommand, IEnumerable<DishDto?>>
    {
        public async Task<IEnumerable<DishDto?>> Handle(CreateDishCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Adding Dishes for the restaurant with id {RestaurantID}", request.RestaurantID);

            var restaurant = await restaurantRepository.GetbyIdAsync(request.RestaurantID) ??
                throw new NotFoundException($"Restaurant {request.RestaurantID} does not exist");

            request.Dishes.ForEach(d => d.RestaurantID = request.RestaurantID);
            var dishList = request.Dishes.Select(d=>DishDto.ToEntity(d)).ToList();
            var results = await dishRepository.Create(dishList); 

            return results.Select(d=>DishDto.FromEntity(d)).ToList();
        }
    }
}
