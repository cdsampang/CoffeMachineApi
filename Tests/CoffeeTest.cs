using CoffeMachineApi.Application.Services;
using NUnit.Framework;

namespace Tests;

public class Tests
{
    private CoffeeService service;

    [SetUp]
    public void Setup()
    {
        CoffeeService.ResetCounter();
        service = new CoffeeService();
    }

    [Test]
    public void BrewCoffee_Returns200OnNormalCall()
    {
        var (response, statusCode) = service.BrewCoffee();

        Assert.AreEqual(200, statusCode);
        Assert.IsNotNull(response);
        Assert.AreEqual("Your piping hot coffee is ready", response!.Message);
        Assert.IsTrue(response.Prepared.Contains("T"));
    }

    [Test]
    public void BrewCoffee_Returns503OnFifthCall()
    {
        var coffeeService = new CoffeeService();
        for (int i = 1; i < 5; i++)
            coffeeService.BrewCoffee();

        var (response, statusCode) = coffeeService.BrewCoffee();

        Assert.AreEqual(503, statusCode);
        Assert.IsNull(response);
    }

    [Test]
    public void BrewCoffee_Returns418OnApril1()
    {
    
        var now = new DateTime(2026, 4, 1);
        var (response, statusCode) = service.BrewCoffee(now);

        Assert.AreEqual(418, statusCode);
        Assert.IsNull(response);
    }

}