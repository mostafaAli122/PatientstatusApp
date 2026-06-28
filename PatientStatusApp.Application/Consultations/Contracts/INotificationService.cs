using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface INotificationService
{
    Task NotifyPatientCallStartedAsync(ConsultationRequest request, VideoSession session, string doctorName, int sourceId, CancellationToken cancellationToken);
}
