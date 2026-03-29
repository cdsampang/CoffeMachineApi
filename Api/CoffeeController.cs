using CoffeMachineApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoffeMachineApi.Api
{
    [ApiController]
    [Route("[controller]")]
    public class CoffeeController : Controller
    {
        private readonly ICoffeeService coffeeService;

        public CoffeeController(ICoffeeService coffeeService)
        {
            this.coffeeService = coffeeService;
        }


        [HttpGet("brew-coffee")]
        public async Task<IActionResult> BrewCoffee()
        {
            var (response, statusCode) = await coffeeService.BrewCoffee();

            if (response == null)
                return StatusCode(statusCode);

            return StatusCode(statusCode, response);

        }
    }
}
