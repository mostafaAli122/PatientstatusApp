using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.UseCases.GetPendingConsultations;

public sealed class GetPendingConsultationsHandler(IConsultationReadRepository repository)
{
    public Task<IReadOnlyList<PendingConsultation>> HandleAsync(GetPendingConsultationsQuery query, CancellationToken cancellationToken)
    {
        return repository.GetPendingAsync(query.DoctorUserId, query.ProjectId, query.SourceId, cancellationToken);
    }
}
