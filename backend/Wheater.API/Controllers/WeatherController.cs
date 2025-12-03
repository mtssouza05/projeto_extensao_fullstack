using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Wheater.API.DTOs;
using Wheater.API.Interfaces;

namespace Wheater.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("GetWeatherByCity")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<WheatherDTO>))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> GetWeatherByCity([FromQuery] long cityId)
        {
            var weatherData = await _weatherService.GetWheather(cityId);

            if (weatherData == null)
            {
                return NotFound(new ApiResponse<object> { Message = "Não foi possível retornar informações climáticas da cidade requisitada", Data = null });
            }

            return Ok(new ApiResponse<WheatherDTO> { Message = "Sucesso", Data = weatherData });
        }

        [HttpGet("CompareCities")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<object>))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        public async Task<IActionResult> CompareCitiesWeather([FromQuery] long cityId1, [FromQuery] long cityId2)
        {
            var firstCityWeather = await _weatherService.GetWheather(cityId1);
            var secondCityWeather = await _weatherService.GetWheather(cityId2);

            if (firstCityWeather == null || secondCityWeather == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Message = "Não foi possível obter dados de uma ou ambas as cidades.",
                    Data = null
                });
            }

            var warmerCity = firstCityWeather.Temperature > secondCityWeather.Temperature
                ? firstCityWeather.City
                : secondCityWeather.City;

            var mostHumid = firstCityWeather.Humidity > secondCityWeather.Humidity 
                ? firstCityWeather.City 
                : secondCityWeather.City;

            var windiest = firstCityWeather.WindSpeed > secondCityWeather.WindSpeed
                ? firstCityWeather.City
                : secondCityWeather.City;

            return Ok(new ApiResponse<object>
            {
                Message = $"Sucesso",
                Data = new
                {
                    hottest = warmerCity,
                    mostHumid = mostHumid,
                    windiest = windiest
                }
            });
        }

        [HttpGet("GetForecast")]
        public async Task<IActionResult> GetForecast([FromQuery] long cityId)
        {
            var forecast = await _weatherService.GetForecast(cityId);

            if (forecast == null || !forecast.Any())
                return NotFound(new ApiResponse<object>
                {
                    Message = "Não foi possível obter previsão",
                    Data = null
                });

            return Ok(new ApiResponse<object>
            {
                Message = $"Sucesso",
                Data = new
                {
                    forecast
                }
            });
        }
    }
}
