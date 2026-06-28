using System.Data;

namespace PatientStatusApp.Infrastructure.Data;

public interface ISqlConnectionFactory
{
    IDbConnection Create();
}
