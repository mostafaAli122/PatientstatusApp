using PatientStatusApp.Application.Consultations.Contracts;

namespace PatientStatusApp.Application.Consultations.UseCases.TrackSession;

public sealed class TrackSessionHandler(IConsultationWorkflowService workflowService)
{
    public async Task HandleAsync(TrackSessionCommand command, CancellationToken cancellationToken)
    {
        await workflowService.TrackSessionAsync(command.VcId, command.SessionId, command.IsEnd, cancellationToken);
    }
}
