using System.Text.Json.Serialization;

namespace Wheater.API.ExternalServices.Models
{
    public class CurrentUnits
    {
        [JsonPropertyName("time")]
        public string Time { get; set; }

        [JsonPropertyName("interval")]
        public string Interval { get; set; }

        [JsonPropertyName("temperature_2m")]
        public string TemperatureUnit { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public string HumidityUnit { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public string WindSpeedUnit { get; set; }
    }
}
