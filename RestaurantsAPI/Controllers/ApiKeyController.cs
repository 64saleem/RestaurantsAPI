using Application.ApiKeys.Commands.Add;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiKeyController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateApiKey([FromBody] CreateApiKeyCommand command)
        {
            var apiKey = await mediator.Send(command); // Send the command to the mediator for processing
            return Ok(new { ApiKey = apiKey });
        }
    }
}
