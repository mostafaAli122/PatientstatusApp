using Microsoft.Extensions.Options;
using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Common;
using PatientStatusApp.Domain.Consultations;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;

namespace PatientStatusApp.Infrastructure.Legacy;

using Microsoft.Extensions.Options;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;

public sealed class LegacyConsultationWorkflowService(
    IConsultationReadRepository readRepository,
    IDapperCommandExecutor dapper,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions) : IConsultationWorkflowService
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public Task<Result> TryAcceptAsync(int vcId, string doctorUserId, int projectId, CancellationToken cancellationToken)
    {
        return TryAcceptInternalAsync(vcId, doctorUserId, projectId, cancellationToken);
    }

    public async Task<Result> CompleteAsync(
        int vcId,
        string acceptedBy,
        int projectId,
        string appointmentNo,
        int patientId,
        string? clientRequestId,
        bool isFollowUp,
        bool isFromVida,
        CancellationToken cancellationToken)
    {
        // TODO: Add Dapper logic for ChargePatient if needed
        // Placeholder: return success
        return Result.Success();
    }

    public Task LogStatusAsync(int vcId, string actorUserId, CallStatus status, string? notes, CancellationToken cancellationToken)
    {
        return dapper.ExecuteAsync(
            _procedures.InsertCallStatusLog,
            new { VC_ID = vcId, DoctorID = actorUserId, CallStatus = (short)status, Notes = notes ?? string.Empty },
            cancellationToken);
    }

    public Task SaveVideoSessionAsync(int vcId, int patientId, string? appointmentNo, VideoSession session, CancellationToken cancellationToken)
    {
        return SaveVideoSessionInternalAsync(vcId, patientId, appointmentNo, session, cancellationToken);
    }

    public Task TrackSessionAsync(int vcId, string sessionId, bool isEnd, CancellationToken cancellationToken)
    {
        return dapper.ExecuteAsync(
            _procedures.TrackSession,
            new { VC_ID = vcId, SessionID = sessionId, IsEnd = isEnd },
            cancellationToken);
    }

    private async Task<Result> TryAcceptInternalAsync(int vcId, string doctorUserId, int projectId, CancellationToken cancellationToken)
    {
        var request = await readRepository.GetByVcIdAsync(vcId, projectId, cancellationToken);
        if (request is null)
        {
            return Result.Failure("Consultation not found.");
        }

        // Add log
        await dapper.ExecuteAsync(
            _procedures.InsertCallStatusLog,
            new { VC_ID = vcId, DoctorID = doctorUserId, CallStatus = (short)CallStatus.AcceptByDoctor, Notes = "" },
            cancellationToken);

        // Update call status (if needed, add a new SP for this)
        // await dapper.ExecuteAsync(_procedures.UpdateCallStatus, ...);

        return Result.Success();
    }

    private async Task SaveVideoSessionInternalAsync(int vcId, int patientId, string? appointmentNo, VideoSession session, CancellationToken cancellationToken)
    {
        await dapper.ExecuteAsync(
            _procedures.SaveSessionStatus,
            new { VC_ID = vcId, SessionID = session.SessionId },
            cancellationToken);

        await dapper.ExecuteAsync(
            _procedures.SaveSessionToken,
            new
            {
                VC_ID = vcId,
                PatientID = patientId,
                AppointmentNo = appointmentNo ?? string.Empty,
                SessionID = session.SessionId,
                TokenID = session.PatientToken
            },
            cancellationToken);
    }
}
