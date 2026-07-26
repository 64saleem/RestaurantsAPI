using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Application.DTO
{
    public  class RestaurantDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public bool HasDelivery { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public List<DishDto> Dishes { get; set; } = [];


        /// <summary>
        /// Extension methods for custom object mapping to improve code reusability and maintainability.
        /// </summary>

        /// Map RestaurantDto from Restaurant entity
        public static RestaurantDto? FromEntity(Restaurant restaurant)
        {
            if (restaurant is null) return null;
            return new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Category = restaurant.Category,
                Description=restaurant.Description,
                HasDelivery = restaurant.HasDelivery,
                Street = restaurant.Address?.Street,
                City = restaurant.Address?.City,
                State = restaurant.Address?.State,
                Dishes = restaurant.Dishes.Select(DishDto.FromEntity).ToList()
            };
        }


        /// Map RestaurantDto entity back to Restaurant
        public static Restaurant? ToEntity(RestaurantDto dto)
        {
            if (dto is null) return null;
            return new Restaurant
            {
                Id = dto.Id,
                Name = dto.Name,
                Category = dto.Category,
                Description = dto.Description,
                HasDelivery = dto.HasDelivery,
                Address = new Address
                {
                    Street = dto.Street,
                    City = dto.City,
                    State = dto.State,
                },
                Dishes = dto.Dishes.Select(DishDto.ToEntity).ToList()
            };
        }

        /// Merge RestaurantDto into existing Restaurant entity
        public static void MergeEntity(Restaurant restaurant, RestaurantDto dto)
        {
            restaurant.Name = dto.Name;
            restaurant.Description = dto.Description;
            restaurant.Category = dto.Category;
            restaurant.HasDelivery = dto.HasDelivery;
            restaurant.Address = new Address
            {
                Street = dto.Street,
                City = dto.City,
                State = dto.State
            };
            restaurant.Dishes = dto.Dishes.Select(DishDto.ToEntity).ToList();
        }
    }
}
