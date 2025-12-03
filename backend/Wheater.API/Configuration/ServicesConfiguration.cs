using AirQuality.API.Configuration.Models;
using AirQuality.API.ExternalServices;
using Microsoft.Extensions.Options;
using Wheater.API.Interfaces;
using Wheater.API.Services;

namespace AirQuality.API.Configuration
{
    public static class ServicesConfiguration
    {

        public static IServiceCollection ConfigureExternalServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OpenMeteoConfig>().BindConfiguration("OpenMeteoConfig");
            services.AddHttpClient<OpenMeteoService>( (serviceProvider, httpClient) =>
            {
                var openMeteoConfig = serviceProvider.GetRequiredService<IOptions<OpenMeteoConfig>>().Value;
                
                httpClient.BaseAddress = new Uri(openMeteoConfig.BaseUrl);
            });

            services.AddScoped<ICityService, CityService>();
            services.AddScoped<IWeatherService, WeatherService>();

            return services;
        }

    }
}
