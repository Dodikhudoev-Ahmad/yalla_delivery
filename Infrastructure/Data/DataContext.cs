using Npgsql;
namespace Infrastructure.Data;

public class DataContext
{
    private const string connnectionstring = "Server=localhost; Port=5432; Database=Yalla-Async-WebApi; Username=postgres; Password=js0770";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connnectionstring);
    }
}