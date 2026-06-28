using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface IConsultationReadRepository
{
    Task<IReadOnlyList<PendingConsultation>> GetPendingAsync(string doctorUserId, int projectId, int sourceId, CancellationToken cancellationToken);

    Task<ConsultationRequest?> GetByVcIdAsync(int vcId, int projectId, CancellationToken cancellationToken);
}
