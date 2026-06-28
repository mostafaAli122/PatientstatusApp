using PatientStatusApp.Domain.Consultations;
using PatientStatusApp.Domain.Common;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface IConsultationWorkflowService
{
    Task<Result> TryAcceptAsync(int vcId, string doctorUserId, int projectId, CancellationToken cancellationToken);

    Task<Result> CompleteAsync(
        int vcId,
        string acceptedBy,
        int projectId,
        string appointmentNo,
        int patientId,
        string? clientRequestId,
        bool isFollowUp,
        bool isFromVida,
        CancellationToken cancellationToken);

    Task LogStatusAsync(int vcId, string actorUserId, CallStatus status, string? notes, CancellationToken cancellationToken);

    Task SaveVideoSessionAsync(int vcId, int patientId, string? appointmentNo, VideoSession session, CancellationToken cancellationToken);

    Task TrackSessionAsync(int vcId, string sessionId, bool isEnd, CancellationToken cancellationToken);
}
