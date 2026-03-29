using CoffeMachineApi.Domain.Models;

namespace CoffeMachineApi.Application.Interfaces
{
    public interface ICoffeeService
    {
        (Coffee? response, int statusCode) BrewCoffee(DateTime? now = null);

    }
}
