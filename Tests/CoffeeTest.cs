using CoffeMachineApi.Application.Services;
using CoffeMachineApi.Infrastructure;
using NUnit.Framework;

namespace Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
        CoffeeService.ResetCounter();
    }

    [Test]
    public async Task BrewCoffee_ReturnsHotCoffee_WhenTempBelow30()
    {
        var fakeWeather = new FakeWeatherService(25);
        var service = new CoffeeService(fakeWeather);

        var (response, statusCode) = await service.BrewCoffee();

        Assert.AreEqual(200, statusCode);
        Assert.AreEqual("Your piping hot coffee is ready", response!.Message);
    }

    [Test]
    public async Task BrewCoffee_ReturnsIcedCoffee_WhenTempAbove30()
    {
        var fakeWeather = new FakeWeatherService(32);
        var service = new CoffeeService(fakeWeather);

        var (response, statusCode) = await service.BrewCoffee();

        Assert.AreEqual(200, statusCode);
        Assert.AreEqual("Your refreshing iced coffee is ready", response!.Message);
    }

    [Test]

    public async Task BrewCoffee_Returns503OnFifthCall()
    {
        var fakeWeather = new FakeWeatherService(32);
        var coffeeService = new CoffeeService(fakeWeather);
        for (int i = 1; i < 5; i++)
            await coffeeService.BrewCoffee();

        var (response, statusCode) = await coffeeService.BrewCoffee();

        Assert.AreEqual(503, statusCode);
        Assert.IsNull(response);
    }

    [Test]
    public async Task BrewCoffee_Returns418OnApril1()
    {
        var fakeWeather = new FakeWeatherService(32);
        var coffeeService = new CoffeeService(fakeWeather);
        var now = new DateTime(2026, 4, 1);
        var (response, statusCode) =await coffeeService.BrewCoffee(now);

        Assert.AreEqual(418, statusCode);
        Assert.IsNull(response);
    }

}