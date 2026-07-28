using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class DishRepository(RestaurantDbContext dbContext) : IDishRepository
    {
        public async Task<Dish> Create(Dish dish)
        {
            dbContext.Add(dish);
            await dbContext.SaveChangesAsync();
            return dish;
        }

        public async Task<List<Dish>> Create(List<Dish> dish)
        {
            dbContext.AddRange(dish);
            await dbContext.SaveChangesAsync();
            return dish;
        }

        public async Task Delete(IEnumerable<Dish> dishes)
        {
            dbContext.RemoveRange(dishes);
            var cnt = await dbContext.SaveChangesAsync();
        }

        public async Task<Dish> GetDish(int restaurantId, int dishId)
        {
            var dish = await dbContext.Dishes.FirstOrDefaultAsync(x => x.RestaurantID == restaurantId && x.Id == dishId);
            return dish;
        }

        public async Task<IEnumerable<Dish>> GetDishes(int restaurantId)
        {
            var dishes = await dbContext.Dishes.Where(x => x.RestaurantID == restaurantId).ToListAsync();
            return dishes;
        }
    }
}
