namespace PatientStatusApp.Infrastructure.Data;

public interface IDapperCommandExecutor
{
    Task<IReadOnlyList<T>> QueryAsync<T>(string storedProcedure, object? parameters, CancellationToken cancellationToken);

    Task<T?> QuerySingleOrDefaultAsync<T>(string storedProcedure, object? parameters, CancellationToken cancellationToken);

    Task<int> ExecuteAsync(string storedProcedure, object? parameters, CancellationToken cancellationToken);
}
