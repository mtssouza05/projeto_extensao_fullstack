using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Repository
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection") ?? "";

            if (string.IsNullOrEmpty(_connectionString))
                throw new ArgumentException("Não foi possível recuperar a connection string");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }
}
