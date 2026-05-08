using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUD_API.DataAccess
{
    public interface IAppDbContext
    {
        IDbConnection CreateConnection();
    }

    public class AppDbContext : IAppDbContext
    {
        private string? connectionString;
    
         public AppDbContext(IConfiguration configuration)
         {
            connectionString = configuration.GetConnectionString("DefaultConnection");
         }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
