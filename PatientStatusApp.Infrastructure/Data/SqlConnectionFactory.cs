using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace PatientStatusApp.Infrastructure.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    public IDbConnection Create()
    {
        var connectionString = configuration.GetConnectionString("PatientStatusDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'PatientStatusDb' is not configured.");
        }

        return new SqlConnection(connectionString);
    }
}
