using CoffeMachineApi.Application.Interfaces;
using CoffeMachineApi.Domain.Models;
using CoffeMachineApi.Infrastructure;

namespace CoffeMachineApi.Application.Services
{
    public class CoffeeService : ICoffeeService
    {
        private static int _callCount = 0;
        private readonly IWeatherService weatherService;
        public CoffeeService(IWeatherService weatherService)
        {
            this.weatherService = weatherService;
        }
        public async Task<(Coffee? response, int statusCode)> BrewCoffee(DateTime? now = null)
        {
            _callCount++;
            var currentDate = now?? DateTime.UtcNow;

            if (currentDate.Month == 4 && currentDate.Day == 1)
            {
                return (null, StatusCodes.Status418ImATeapot);
            }

            if (_callCount % 5 == 0)
            {
                return (null, StatusCodes.Status503ServiceUnavailable);
            }

            var temp = await weatherService.GetCurrentTemperatureAsync();
            string coffeeType = temp.HasValue && temp > 30 ? "refreshing iced" : "piping hot";
            var response = new Coffee
            {
                Message = $"Your {coffeeType} coffee is ready",
                Prepared = currentDate.ToString("o")
            };

            return (response, StatusCodes.Status200OK);

        }
        public static void ResetCounter() => _callCount = 0;

    }
}
