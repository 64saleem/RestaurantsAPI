using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Domain.Exceptions;
using Application.Restaurants.Commands.Create;
using MediatR;
using FluentValidation;
using Application.Restaurants.Queries.GetAllRestaurants;
using Application.Restaurants.Queries.GetRestaurantById;
using Application.Restaurants.Commands.Delete;
using Application.Restaurants.Commands.Update;
using Microsoft.AspNetCore.Authorization;

namespace RestaurantsAPI.Controllers
{
    [Route("api/Restaurants")]
    [ApiController]
    public class RestaurantController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetRestaurants()
        {
            var result = await mediator.Send(new GetAllRestaurantsQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRestaurant([FromRoute] int id)
        {
                var result = await mediator.Send(new GetRestaurantByIdQuery { Id = id });
                return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddRestaurant([FromBody] CreateRestaurantCommand command)
        {
            var RestaurantID = await mediator.Send(command);
            return CreatedAtAction(nameof(GetRestaurant), new { id = RestaurantID }, null);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRestaurant([FromRoute] int id)
        {
             await mediator.Send(new DeleteRestaurantCommand(id));
             return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateRestaurant([FromRoute] int id, [FromBody] UpdateRestaurantCommand command)
        {
            command.Id = id;
            await mediator.Send(command);
            return NoContent();
        }
    }
}
