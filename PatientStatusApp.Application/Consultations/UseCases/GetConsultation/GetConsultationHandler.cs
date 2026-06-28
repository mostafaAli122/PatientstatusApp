using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.UseCases.GetConsultation;

public sealed class GetConsultationHandler(IConsultationReadRepository readRepository)
{
    public async Task<ConsultationRequest?> HandleAsync(GetConsultationQuery query, CancellationToken cancellationToken) =>
        await readRepository.GetByVcIdAsync(query.VcId, query.ProjectId, cancellationToken);
}
