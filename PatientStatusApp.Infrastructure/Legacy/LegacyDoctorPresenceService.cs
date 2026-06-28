using PatientStatusApp.Application.Doctors.Contracts;
using PatientStatusApp.Domain.Common;
using PatientStatusApp.Domain.Doctors;

namespace PatientStatusApp.Infrastructure.Legacy;

/// <summary>
/// Adapter over the legacy DoctorApp + ER_VirtualCall SOAP services for doctor presence tracking.
/// </summary>
using Microsoft.Extensions.Options;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;

public sealed class LegacyDoctorPresenceService(
    IDapperCommandExecutor dapper,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions) : IDoctorPresenceService
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public async Task<Result> UpdateStatusAsync(
        string userId,
        int doctorId,
        int projectId,
        DoctorStatus status,
        CancellationToken cancellationToken)
    {
        // TODO: Add proper stored procedure for doctor login status update
        var affected = await dapper.ExecuteAsync(
            _procedures.UpdateDoctorLogin,
            new { UserId = userId, ProjectId = projectId, Status = (short)status },
            cancellationToken);
        return affected > 0 ? Result.Success() : Result.Failure("Failed to update doctor status.");
    }

    public async Task<Result> LogActivityAsync(
        int doctorId,
        int projectId,
        DoctorStatus status,
        CancellationToken cancellationToken)
    {
        // TODO: Add proper stored procedure for doctor activity log
        var affected = await dapper.ExecuteAsync(
            _procedures.InsertDoctorActivity,
            new { DoctorId = doctorId, ProjectId = projectId, Status = (short)status },
            cancellationToken);
        return affected > 0 ? Result.Success() : Result.Failure("Failed to log doctor activity.");
    }
}
