using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.UseCases.CompleteConsultation;

public sealed class CompleteConsultationHandler(IConsultationWorkflowService workflowService)
{
    public async Task<CompleteConsultationResult> HandleAsync(CompleteConsultationCommand command, CancellationToken cancellationToken)
    {
        var completeResult = await workflowService.CompleteAsync(
            command.VcId,
            command.AcceptedBy,
            command.ProjectId,
            command.AppointmentNo,
            command.PatientId,
            command.ClientRequestId,
            command.IsFollowUp,
            command.IsFromVida,
            cancellationToken);

        if (!completeResult.IsSuccess)
        {
            return new CompleteConsultationResult(false, completeResult.Message);
        }

        await workflowService.LogStatusAsync(
            command.VcId,
            command.AcceptedBy,
            CallStatus.CompletedWithCharge,
            "Completed and charged",
            cancellationToken);

        return new CompleteConsultationResult(true, "Consultation completed.");
    }
}
