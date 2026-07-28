using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    internal class RestaurantRepository(RestaurantDbContext dbcontext) : IRestaurantRepository
    {
        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            var restaurants = await dbcontext.Restaurants.Include(r=>r.Dishes).ToListAsync();
            return restaurants;
        }

        public async Task<Restaurant?> GetbyIdAsync(int restaurantId)
        {
            var restaurant = await dbcontext.Restaurants.Include(d => d.Dishes).FirstOrDefaultAsync(r=> r.Id== restaurantId);
            return restaurant;
        }

        public async Task<int> Create(Restaurant restaurant)
        {
            dbcontext.Restaurants.Add(restaurant);
            await dbcontext.SaveChangesAsync();
            return restaurant.Id;
        }

        public async Task Delete(Restaurant restaurant)
        {
            dbcontext.Restaurants.Remove(restaurant);
            await dbcontext.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await dbcontext.SaveChangesAsync();
        }
    }
}
