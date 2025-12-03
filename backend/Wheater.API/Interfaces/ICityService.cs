using Domain.Models;
using Wheater.API.DTOs;

namespace Wheater.API.Interfaces
{
    public interface ICityService
    {
        Task<City> GetCityByIdAsync(long cityId);
        Task<IEnumerable<CityDTO>> ListCitiesAsync();
    }
}
