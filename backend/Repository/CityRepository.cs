using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Data.SqlClient;

namespace Repository
{
    public class CityRepository : ICityRepository
    {
        private readonly DapperContext _context;
        public CityRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<City>> GetCitiesAsync()
        {
            IEnumerable<City> cities = new List<City>();

            string query = @"SELECT * FROM City";

            using (var connection = _context.CreateConnection())
            {
                cities = await connection.QueryAsync<City>(query);
            }

            return cities;
        }

        public async Task<City?> GetCityAsync(long cityId)
        {
            City city = new City();

            string query = @"SELECT * FROM City WHERE Id = @Id";
            var parametros = new DynamicParameters();
            parametros.Add("@Id", cityId);

            using (var connection = _context.CreateConnection())
            {
                city = await connection.QueryFirstOrDefaultAsync<City>(query, parametros);
            }

            return city;
        }

    }
}
