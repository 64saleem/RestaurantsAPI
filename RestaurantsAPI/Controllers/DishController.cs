using Application.DTO;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantsAPI.Controllers
{
    [Route("api/{restaurantId}/dishes/")]
    [ApiController]
    public class DishController(IDishService dishService) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetDishes([FromRoute] int restaurantId)
        {
            var results = await dishService.GetDishesAsync(restaurantId);
            return Ok(results);
        }

        [HttpGet("{dishId}")]
        public async Task<IActionResult> GetDish([FromRoute] int restaurantId,int dishId)
        {
            var results = await dishService.GetDishAsync(restaurantId,dishId);
            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> AddDishes([FromRoute] int restaurantId, [FromBody] List<DishDto> dish)
        {
            var dDto = await dishService.AddDishesAsync(restaurantId, dish);
            return Created();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDishAsync([FromRoute] int restaurantId)
        {
            await dishService.DeleteDishAync(restaurantId);
            return NoContent();
        }
    }
}
