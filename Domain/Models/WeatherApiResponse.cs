using System.Text.Json.Serialization;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace CoffeMachineApi.Domain.Models
{
    public class WeatherApiResponse
    {
        public Location? Location { get; set; }
        public CurrentWeather? Current { get; set; }


    }
    public class Location
    {
        public string? Name { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string? Tz_Id { get; set; }
        public string? Localtime { get; set; }
    }
    public class CurrentWeather
    {
        [JsonPropertyName("temp_c")]

        public double TempC { get; set; }
        [JsonPropertyName("temp_f")]

        public double TempF { get; set; }
        public Condition? Condition { get; set; }
    }

    public class Condition
    {
        public string? Text { get; set; }
        public string? Icon { get; set; }
        public int Code { get; set; }
    }

}
