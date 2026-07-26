using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTO
{
    public class DishDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Calories { get; set; }


        /// <summary>
        /// Extension methods for custom object mapping to improve code reusability and maintainability.
        /// </summary>

        /// Map Dish entity to DishDto
        public static DishDto FromEntity(Dish dish)
        {
            return new DishDto
            {
                Id = dish.Id,
                Name = dish.Name,
                Price = dish.Price,
                Calories = dish.Calories
            };
        }

        /// Map DishDto entity back to Dish
        public static Dish ToEntity(DishDto dto)
        {
            return new Dish
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Calories = dto.Calories
            };
        }
    }

}
