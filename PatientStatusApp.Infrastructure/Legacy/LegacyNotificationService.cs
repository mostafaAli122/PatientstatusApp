using Microsoft.Extensions.Logging;
using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class LegacyNotificationService(ILogger<LegacyNotificationService> logger) : INotificationService
{
    public Task NotifyPatientCallStartedAsync(ConsultationRequest request, VideoSession session, string doctorName, int sourceId, CancellationToken cancellationToken)
    {
        // TODO: Replace with adapters for FCM/VoIP/Firebase based on source and device metadata.
        logger.LogInformation(
            "Patient notification queued. VCID={VcId}, PatientId={PatientId}, Session={SessionId}, SourceId={SourceId}",
            request.VcId,
            request.PatientId,
            session.SessionId,
            sourceId);

        return Task.CompletedTask;
    }
}
