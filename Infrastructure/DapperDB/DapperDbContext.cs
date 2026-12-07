using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DapperDB
{
    public class DapperDbContext
    {
        public class DbContext
        {
            private readonly IConfiguration _configuration;
            private readonly string connectionstring;

            public DbContext(IConfiguration configuration)
            {
                this._configuration = configuration;
                this.connectionstring = this._configuration.GetConnectionString("connection")
                    ?? throw new ApplicationException("Connection string 'connection' not found in configuration.");
            }

            public IDbConnection CreateConnection() => new SqlConnection(connectionstring);
        }
    }
}
