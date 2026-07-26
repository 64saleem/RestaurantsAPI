using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata;
using System.Text;

namespace Infrastructure.Persistence
{
    public class RestaurantDbContext(DbContextOptions<RestaurantDbContext> options, IConfiguration configuration) : DbContext(options)
    {
        internal DbSet<Restaurant> Restaurants { get; set; }
        internal DbSet<Dish> Dishes { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer(configuration.GetConnectionString("RestaurantDB"));
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Restaurant>().HasData(
                 new Restaurant
                 {
                     Id = 1,
                     Name = "Pizza Hut",
                     Description = "Best pizza in town",
                     Category = "Italian",
                     HasDelivery = true,
                 },
                new Restaurant
                {
                    Id = 2,
                    Name = "Empire",
                    Description = "Best kebabs",
                    Category = "Mughlai",
                    HasDelivery = true,
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Meghana",
                    Description = "Best Biriyani",
                    Category = "Andhra",
                    HasDelivery = true,
                });
            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Margherita Pizza", Price = 12.99m, RestaurantID = 1 },
                new Dish { Id = 2, Name = "Pepperoni Pizza", Price = 14.99m, RestaurantID = 1 },
                new Dish { Id = 3, Name = "Chicken Kebab", Price = 16.99m, RestaurantID = 2 },
                new Dish { Id = 4, Name = "Lamb Kebab", Price = 18.99m, RestaurantID = 2 },
                new Dish { Id = 5, Name = "Chicken Biriyani", Price = 15.99m, RestaurantID = 3 },
                new Dish { Id = 6, Name = "Mutton Biriyani", Price = 17.99m, RestaurantID = 3 }
            );

            modelBuilder.Entity<Restaurant>().OwnsOne(r => r.Address).HasData(
                new { RestaurantId = 1, City = "Bangalore", Street = "church street", ZipCode = "10001", State = "KA" },
                new { RestaurantId = 2, City = "Bangalore", Street = "Richmond town", ZipCode = "10002", State = "KA" },
                new { RestaurantId = 3, City = "Bangalore", Street = "Residency Road", ZipCode = "10003", State = "KA" }
            );

        }

    }
}
