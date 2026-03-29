using CoffeMachineApi.Domain.Models;

namespace CoffeMachineApi.Infrastructure
{
    public interface IWeatherService
    {
        Task<double?> GetCurrentTemperatureAsync(string city = "Manila");
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient httpClient;
        private readonly string apiKey;

        public WeatherService(HttpClient httpClient, IConfiguration config)
        {
            this.httpClient= httpClient;
            apiKey = config["WeatherApi:ApiKey"] ?? "";
        }

        public async Task<double?> GetCurrentTemperatureAsync(string city = "Manila")
        {
            var url = $"http://api.weatherapi.com/v1/current.json?key={apiKey}&q={city}&aqi=no";
            var response = await httpClient.GetFromJsonAsync<WeatherApiResponse>(url);
            return response?.Current?.TempC;
        }


    }
}
