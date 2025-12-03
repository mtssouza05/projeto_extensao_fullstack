using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wheater.API.DTOs;
using Wheater.API.Interfaces;

namespace Wheater.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet("ListCities")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<List<CityDTO>>))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(object))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(object))]
        public async Task<IActionResult> ListCities()
        {
            var cities = await _cityService.ListCitiesAsync();

            if (cities == null || !cities.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    Message = "Não foi possível retornar as cidades",
                    Data = null
                });
            }

            return Ok(new ApiResponse<IEnumerable<CityDTO>>
            {
                Message = "Sucesso",
                Data = cities
            });
        }
    }
}
