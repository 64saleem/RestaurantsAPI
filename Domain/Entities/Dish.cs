using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        //public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Calories { get; set; }
        public int RestaurantID { get; set; }
    }
}
