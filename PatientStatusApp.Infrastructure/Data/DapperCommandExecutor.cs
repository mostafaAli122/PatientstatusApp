using Dapper;
using System.Data;

namespace PatientStatusApp.Infrastructure.Data;

public sealed class DapperCommandExecutor(ISqlConnectionFactory connectionFactory) : IDapperCommandExecutor
{
    public async Task<IReadOnlyList<T>> QueryAsync<T>(string storedProcedure, object? parameters, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        var command = new CommandDefinition(
            storedProcedure,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<T>(command);
        return rows.AsList();
    }

    public async Task<T?> QuerySingleOrDefaultAsync<T>(string storedProcedure, object? parameters, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        var command = new CommandDefinition(
            storedProcedure,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<T>(command);
    }

    public async Task<int> ExecuteAsync(string storedProcedure, object? parameters, CancellationToken cancellationToken)
    {
        using var connection = connectionFactory.Create();
        var command = new CommandDefinition(
            storedProcedure,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command);
    }
}
