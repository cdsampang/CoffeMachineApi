using CoffeMachineApi.Application.Interfaces;
using CoffeMachineApi.Domain.Models;

namespace CoffeMachineApi.Application.Services
{
    public class CoffeeService : ICoffeeService
    {
        private static int _callCount = 0;


        public (Coffee? response, int statusCode) BrewCoffee(DateTime? now = null)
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

            var response = new Coffee
            {
                Message = "Your piping hot coffee is ready",
                Prepared = currentDate.ToString("o")
            };

            return (response, StatusCodes.Status200OK);

        }
        public static void ResetCounter() => _callCount = 0;

    }
}
