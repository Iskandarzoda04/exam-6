using System.Data;
using Npgsql;
namespace Infrastructure.Data;

public class DataContext
{
    public readonly string connectionString = "Server=localhost;Database=exa 6;User Id=postgres;Password=12345";
   


     public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
        
}



