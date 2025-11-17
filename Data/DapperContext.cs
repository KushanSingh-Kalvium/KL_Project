using System.Data;
using System.Data.SqlClient;

namespace InvoiceSystem.Data
{
    public class DapperContext
    {
        private readonly IConfiguration _config;
        public string ConnectionString { get; }

        public DapperContext(IConfiguration config)
        {
            _config = config;
            ConnectionString = _config.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
    }
}
