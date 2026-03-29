namespace CoffeMachineApi.Infrastructure
{
    public class FakeWeatherService : IWeatherService
    {
        private readonly double? _temp;

        public FakeWeatherService(double? temp)
        {
            _temp = temp;
        }

        public async Task<double?> GetCurrentTemperatureAsync(string city = "Manila")
        {
            // Return fixed temperature for testing
            return await Task.FromResult(_temp);
        }

    }
}
