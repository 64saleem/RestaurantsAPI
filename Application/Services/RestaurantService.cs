using Application.DTO;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Application.Services
{
    internal class RestaurantService(IRestaurantRepository restaurantRepository,ILogger<RestaurantService> logger, IMapper mapper) : IRestaurantService
    {
        public async Task<IEnumerable<Restaurant>> GetAllRestaurantsWithoutDtoAsync()
        {
            logger.LogInformation("Fetching all restaurants...");
            return await restaurantRepository.GetAllAsync();
        }

        public async Task<IEnumerable<RestaurantDto?>> GetAllRestaurantsAsync()
        {
            logger.LogInformation("Fetching all restaurants...");
            var restaurants = await restaurantRepository.GetAllAsync();
            var dto = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
            return dto;
        }

        public async Task<RestaurantDto> GetRestaurantAsync(int id)
        {
            logger.LogInformation("Fetching restaurant...");
            var restaurant = await restaurantRepository.GetbyIdAsync(id)?? throw new NotFoundException($"Restaurant {id} does not exist");
            var dto = mapper.Map<RestaurantDto>(restaurant);
            return dto;
        }

        public async Task<int> AddRestaurantAsync(RestaurantDto Dto)
        {
            logger.LogInformation("Adding restaurant...");
            var restaurant =mapper.Map<Restaurant>(Dto);
            return await restaurantRepository.Create(restaurant);
        }

        public async Task DeleteRestaurantAsync(int id)
        {
            logger.LogInformation("Deleting restaurant...");
            var restaurant = await restaurantRepository.GetbyIdAsync(id)?? throw new NotFoundException($"Restaurant {id} does not exist");
            await restaurantRepository.Delete(restaurant);
        }

        public async Task UpdateRestaurantAsync(int id, RestaurantDto dto)
        {
            logger.LogInformation("Updating restaurant...");
            var restaurant = await restaurantRepository.GetbyIdAsync(id) ?? throw new NotFoundException($"Restaurant {id} does not exist"); ;
            mapper.Map(dto,restaurant);
            await restaurantRepository.SaveChangesAsync();
        }
    }
}
