using Application.Dishes.Commands.Add;
using Application.Dishes.Commands.Delete;
using Application.Dishes.Queries.GetDish;
using Application.DTO;
using Application.Restaurants.Queries.GetRestaurantById;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantsAPI.Controllers
{
    [Route("api/{restaurantId}/dishes/")]
    [ApiController]
    public class DishController(IMediator mediator) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetDishes([FromRoute] int restaurantId)
        {
            var results = await mediator.Send(new GetRestaurantByIdQuery { Id = restaurantId });
            return Ok(results.Dishes);
        }

        [HttpGet("{dishId}")]
        public async Task<IActionResult> GetDish([FromRoute] int restaurantId,int dishId)
        {
            var results = await mediator.Send(new GetDishByIdQuery(restaurantId,dishId));
            return Ok(results);
        }

        [HttpPost]
        public async Task<IActionResult> AddDishes([FromRoute] int restaurantId, [FromBody] List<DishDto> dishes)
        {
            var command = new CreateDishCommand(restaurantId, dishes);
            var dDto = await mediator.Send(command);
            return Created();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDishAsync([FromRoute] int restaurantId)
        {
            await mediator.Send(new DeleteDishCommand(restaurantId));
            return NoContent();
        }
    }
}
