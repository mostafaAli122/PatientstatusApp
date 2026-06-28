using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface IVideoSessionService
{
    Task<VideoSession> CreateAsync(ConsultationRequest request, string doctorUserId, string doctorName, CancellationToken cancellationToken);
}
