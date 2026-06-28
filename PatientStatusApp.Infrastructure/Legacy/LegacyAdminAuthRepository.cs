using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;
using System.Data;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class AdminUser
{
    public int ID { get; init; }
    public int UserID { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}

public sealed class AdminRole
{
    public int RoleID { get; init; }
    public string RoleName { get; init; } = string.Empty;
}

public sealed class AdminAuthResult
{
    public AdminUser? Admin { get; init; }
    public IReadOnlyList<AdminRole> Roles { get; init; } = [];
    public bool IsAuthenticated => Admin is not null;
}

public sealed class LegacyAdminAuthRepository(
    ISqlConnectionFactory connectionFactory,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions,
    ILogger<LegacyAdminAuthRepository> logger)
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public async Task<AdminAuthResult> AuthenticateAsync(string userName, string password, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            using var multi = await connection.QueryMultipleAsync(
                _procedures.AdminSelectAdmin,
                new { UserName = userName, Password = password },
                commandType: CommandType.StoredProcedure);

            var admins = (await multi.ReadAsync<AdminUser>()).ToList();
            var roles = multi.IsConsumed ? [] : (await multi.ReadAsync<AdminRole>()).ToList();

            if (admins.Count == 0)
                return new AdminAuthResult();

            return new AdminAuthResult { Admin = admins[0], Roles = roles };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Admin authentication failed for user {UserName}.", userName);
            throw;
        }
    }
}
