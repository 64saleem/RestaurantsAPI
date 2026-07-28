using Application.DTO;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class DishService(IRestaurantRepository restaurantRepository, IDishRepository dishRepository, ILogger<DishService> logger) : IDishService
    {
        public async Task<DishDto> GetDishAsync(int restaurantId, int dishId)
        {
            logger.LogInformation("Getting Dish..");
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId) ?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var dish = DishDto.FromEntity(restaurant.Dishes.FirstOrDefault(x => x.Id == dishId)!) ?? throw new NotFoundException($"Dish {dishId} does not exist");
            return dish;
        }

        public async Task<IEnumerable<DishDto>> GetDishesAsync(int restaurantId)
        {
            logger.LogInformation("Getting Dishes..");
            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId) ?? throw new NotFoundException($"Restaurant {restaurantId} does not exist");
            var rDto = RestaurantDto.FromEntity(restaurant);
            return rDto.Dishes;
        }
        public async Task<List<DishDto>> AddDishesAsync(int restaurantId, List<DishDto> dDto)
        {
            logger.LogInformation("Adding Dish...");

            var restaurant = await restaurantRepository.GetbyIdAsync(restaurantId)?? throw new NotFoundException($"Restaurant {restaurantId} does not exist"); ;
            dDto.ForEach(x => x.RestaurantID = restaurantId);
            List<Dish> dishList = dDto.Select(x => DishDto.ToEntity(x)).ToList();
            var results = await dishRepository.Create(dishList);
            return results.Select(x => DishDto.FromEntity(x)).ToList()!;
        }

        public async Task DeleteDishAync(int restaurantId)
        {
            logger.LogInformation("Deleting Dish...");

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
           
            var dish = DishDto.ToEntity(dDto);
            var results = await dishRepository.Create(dish);
            return DishDto.FromEntity(results);
        }
    }
}
