using AirQuality.API.ExternalServices;
using Domain.Interfaces;
using Domain.Models;
using Wheater.API.DTOs;
using Wheater.API.ExternalServices.Models;
using Wheater.API.Interfaces;

namespace Wheater.API.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly ICityService _cityService;
        private readonly OpenMeteoService _openMeteo;

        public WeatherService(ICityService cityService, OpenMeteoService openMeteo)
        {
            _cityService = cityService;
            _openMeteo = openMeteo;
        }

        public async Task<WheatherDTO> GetWheather(long cityId)
        {
            City cidade = await _cityService.GetCityByIdAsync(cityId);

            if (cidade == null)
                throw new Exception("Não foi possível recuperar informações sobre a cidade");

            WheatherResponse wheater = await _openMeteo.GetWheater(cidade.Latitude.ToString(), cidade.Longitude.ToString());

            return new WheatherDTO()
            {
                City = cidade.Name,
                Temperature = wheater.Current.Temperature,
                Humidity = wheater.Current.Humidity,
                WindSpeed = wheater.Current.WindSpeed
            };
        }

        public async Task<List<HourlyData>> GetForecast(long cityId)
        {
            City cidade = await _cityService.GetCityByIdAsync(cityId);

            if (cidade == null)
                throw new Exception("Não foi possível recuperar informações sobre a cidade");

            WeatherForecast? forecast = await _openMeteo.GetForecast(cidade.Latitude.ToString(), cidade.Longitude.ToString());

            if (forecast == null)
                throw new Exception("Não foi possível recuperar informações sobre a previsão do tempo");

            var hourlyDataList = forecast.Hourly.Time.Select((t, i) => new HourlyData
            {
                Time = DateTime.Parse(t),
                Temperature = forecast.Hourly.Temperature2m[i],
                Humidity = forecast.Hourly.RelativeHumidity2m[i],
                WinSpeed = forecast.Hourly.WindSpeed10m[i]
            }).ToList();

            return hourlyDataList;
        }
    }
}
