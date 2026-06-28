using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Common;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Infrastructure.Legacy;

/// <summary>
/// Adapter over the legacy DoctorApp/ER_VirtualCall SOAP services for patient transfer operations.
/// Each TODO marks the exact legacy method to wire up.
/// </summary>
using Microsoft.Extensions.Options;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;

public sealed class LegacyTransferService(
    IDapperCommandExecutor dapper,
    IConsultationWorkflowService workflowService,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions) : ITransferService
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public async Task<Result> TransferToAdminAsync(
        int vcId,
        string actorUserId,
        int projectId,
        string? notes,
        CancellationToken cancellationToken)
    {
        await workflowService.LogStatusAsync(vcId, actorUserId, CallStatus.TransferToDispatcher, notes, cancellationToken);
        var affected = await dapper.ExecuteAsync(
            _procedures.InsertCallStatusLog,
            new { VC_ID = vcId, DoctorID = actorUserId, CallStatus = (short)CallStatus.TransferToDispatcher, Notes = notes ?? string.Empty },
            cancellationToken);
        return affected > 0 ? Result.Success("Transferred to admin.") : Result.Failure("Failed to transfer to admin.");
    }

    public async Task<Result> TransferToServiceAsync(
        int vcId,
        int targetServiceId,
        int originClinicId,
        string actorDoctorId,
        int projectId,
        string? notes,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(actorDoctorId, out var actorDoctorIdInt))
        {
            return Result.Failure("Actor doctor id must be numeric for legacy transfer service.");
        }

        // TODO: Implement transfer to service using Dapper if needed
        await workflowService.LogStatusAsync(vcId, actorDoctorId, CallStatus.TransferToDispatcher, notes, cancellationToken);
        return Result.Success("Transferred to service.");
    }
}
