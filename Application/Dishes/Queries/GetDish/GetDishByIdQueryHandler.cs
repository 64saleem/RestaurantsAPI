using Application.DTO;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dishes.Queries.GetDish
{
    public class GetDishByIdQueryHandler(IRestaurantRepository restaurantRepository, ILogger<GetDishByIdQueryHandler> logger) : IRequestHandler<GetDishByIdQuery, DishDto>
    {
        public async Task<DishDto> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting Dish with id {DishId} for the restaurant with id {RestaurantId}", request.DishId, request.RestaurantId);
            var restaurant = await restaurantRepository.GetbyIdAsync(request.RestaurantId) ?? throw new NotFoundException($"Restaurant {request.RestaurantId} does not exist");
            var dish = DishDto.FromEntity(restaurant.Dishes.FirstOrDefault(x => x.Id == request.DishId)!) ?? throw new NotFoundException($"Dish {request.DishId} does not exist");
            return dish;
        }
    }
}
