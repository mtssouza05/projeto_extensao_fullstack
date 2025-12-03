using Domain.Interfaces;
using Wheater.API.DTOs;
using Wheater.API.Interfaces;
using Domain.Models;

namespace Wheater.API.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;

        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<IEnumerable<CityDTO>> ListCitiesAsync()
        {
            var cities = await _cityRepository.GetCitiesAsync();

            return cities.Select(c => MapCityDTO(c)).ToList();
        }

        public async Task<City> GetCityByIdAsync(long cityId)
        {
            return await _cityRepository.GetCityAsync(cityId);
        }


        #region Metodos Utilitarios
        public CityDTO MapCityDTO(City city)
        {
            return new CityDTO()
            {
                Id = city.Id,
                Name = city.Name
            };
        }


        #endregion

    }
}
