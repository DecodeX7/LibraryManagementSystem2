using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace LibraryManagementSystem2.Data
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public class DapperContext
    {
        private readonly IConfiguration _config;
        private readonly string _connectionString;

        public DapperContext(IConfiguration config)
        {
            _config = config;
            _connectionString = _config.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);

        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}
