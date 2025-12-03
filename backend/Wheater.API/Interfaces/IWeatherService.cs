using Wheater.API.DTOs;

namespace Wheater.API.Interfaces
{
    public interface IWeatherService
    {
        Task<WheatherDTO> GetWheather(long cityId);
        Task<List<HourlyData>> GetForecast(long cityId);
    }
}
