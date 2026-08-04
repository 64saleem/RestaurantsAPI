using Application.DTO;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class DishService(IRestaurantRepository restaurantRepository, IDishRepository dishRepository, ILogger<DishService> logger, IMapper mapper) : IDishService
    {
        public async Task<DishDto> GetDishAsync(int restaurantId, int dishId)
        {
            logger.LogInformation("Getting Dish..");
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId) ?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var dish = mapper.Map<DishDto>(restaurant.Dishes.FirstOrDefault(x => x.Id == dishId)!) ?? throw new NotFoundException($"Dish {dishId} does not exist");
            return dish;
        }

        public async Task<IEnumerable<DishDto>> GetDishesAsync(int restaurantId)
        {
            logger.LogInformation("Getting Dishes..");
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId) ?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var rDto = mapper.Map<RestaurantDto>(restaurant);
            return rDto.Dishes;
        }
        public async Task<List<DishDto>> AddDishesAsync(int restaurantId, List<DishDto> dDto)
        {
            logger.LogInformation("Adding Dishes...");
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId)?? throw new NotFoundException($"Restaurant {restaurantId} does not exist"); ;
            dDto.ForEach(x => x.RestaurantID = restaurantId);
            var dishList =  mapper.Map<List<Dish>>(dDto);
            var results = await dishRepository.Create(dishList);
            return mapper.Map<List<DishDto>>(results);
        }

        public async Task DeleteDishAync(int restaurantId)
        {
            logger.LogInformation("Deleting Dishes...");

            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId)?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var dishes = restaurant.Dishes;
            await dishRepository.Delete(dishes);
        }

        /// Additional example to illustrate adding single dish entity
        public async Task<DishDto> AddDishAsync(int restaurantId, DishDto dDto)
        {
            logger.LogInformation("Adding Dish...");
            dDto.RestaurantID = restaurantId;
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId)?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var dish = mapper.Map<Dish>(dDto);
            var results = await dishRepository.Create(dish);
            return mapper.Map<DishDto>(results);
        }
    }
}
