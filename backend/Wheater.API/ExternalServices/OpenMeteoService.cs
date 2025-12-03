using System.Text.Json;
using System.Text.Json.Serialization;
using Wheater.API.DTOs;
using Wheater.API.ExternalServices.Models;

namespace AirQuality.API.ExternalServices
{
    public class OpenMeteoService
    {
        private HttpClient _httpClient;

        public OpenMeteoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WheatherResponse> GetWheater(string latitude, string longitude)
        {
            var response = await _httpClient.GetAsync($"https://api.open-meteo.com/v1/forecast?latitude={latitude.Replace(",", ".")}&longitude={longitude.Replace(",", ".")}&current=temperature_2m,relative_humidity_2m,wind_speed_10m");
            if (!response.IsSuccessStatusCode)
                throw new Exception("Não foi possível recuperar informações sobre o clima");

            var content = await response.Content.ReadAsStringAsync();
            var weather = JsonSerializer.Deserialize<WheatherResponse>(content);

            if (weather == null)
                throw new Exception("Não foi possível recuperar informações sobre o clima");

            return weather;
        }

        public async Task<WeatherForecast?> GetForecast(string latitude, string longitude)
        {
            var response = 
                await _httpClient.GetAsync($"https://api.open-meteo.com/v1/forecast?latitude={latitude.Replace(",", ".")}&longitude={longitude.Replace(",", ".")}&hourly=temperature_2m,relative_humidity_2m,wind_speed_10m&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=America/Sao_Paulo");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Não foi possível recuperar informações sobre o clima");

            var content = await response.Content.ReadAsStringAsync();
            var weatherForecast = JsonSerializer.Deserialize<WeatherForecast>(content);

            return weatherForecast;
        }
    }
}
