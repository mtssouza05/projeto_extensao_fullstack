using System.Text.Json.Serialization;

namespace Wheater.API.DTOs
{
    public record HourlyUnits
    {
        [JsonPropertyName("time")]
        public string Time { get; set; }

        [JsonPropertyName("temperature_2m")]
        public string Temperature2m { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public string RelativeHumidity2m { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public string WindSpeed10m { get; set; }
    }
}
