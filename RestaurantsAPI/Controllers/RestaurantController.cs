using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Services;
using Domain.Entities;
using Application.DTO;
using Domain.Exceptions;

namespace RestaurantsAPI.Controllers
{
    [Route("api/Restaurants")]
    [ApiController]
    public class RestaurantController(IRestaurantService restaurantService) : ControllerBase
    {
        [HttpGet]
        [Route("raw")]
        /// This method demonstrates an example where view models or DTOs are not used, returning all properties of the object directly.
        public async Task<IActionResult> GetRawRestaurants()
        {
            var result = await restaurantService.GetAllRestaurantsWithoutDtoAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetRestaurants()
        {
            var result = await restaurantService.GetAllRestaurantsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRestaurant([FromRoute] int id)
        {
                var result = await restaurantService.GetRestaurantAsync(id);
                return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddRestaurant([FromBody] RestaurantDto restaurant)
        {
            var RestaurantID = await restaurantService.AddRestaurantAsync(restaurant);
            return CreatedAtAction(nameof(GetRestaurant), new { id = RestaurantID }, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurant([FromRoute] int id)
        {
             await restaurantService.DeleteRestaurantAsync(id);
             return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateRestaurant([FromRoute] int id, [FromBody] RestaurantDto restaurant)
        {
            await restaurantService.UpdateRestaurantAsync(id, restaurant);
            return NoContent();
        }
    }
}
