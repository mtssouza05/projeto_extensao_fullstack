using Microsoft.Extensions.DependencyInjection;
using Domain.Interfaces;

namespace Repository.Configuration
{
    public static class ExportConfiguration
    {
        public static IServiceCollection RepositoryServices(this IServiceCollection services)
        {
            services.AddSingleton<DapperContext>();
            services.AddScoped<ICityRepository, CityRepository>();

            return services;
        }
    }
}
