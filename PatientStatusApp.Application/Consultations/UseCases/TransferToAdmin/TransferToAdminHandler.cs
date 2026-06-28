using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.UseCases.TransferToAdmin;

public sealed class TransferToAdminHandler(
    ITransferService transferService,
    IConsultationWorkflowService workflowService)
{
    public async Task<TransferToAdminResult> HandleAsync(TransferToAdminCommand command, CancellationToken cancellationToken)
    {
        var result = await transferService.TransferToAdminAsync(
            command.VcId,
            command.ActorUserId,
            command.ProjectId,
            command.Notes,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return new TransferToAdminResult(false, result.Message);
        }

        await workflowService.LogStatusAsync(
            command.VcId,
            command.ActorUserId,
            CallStatus.TransferToDispatcher,
            command.Notes,
            cancellationToken);

        return new TransferToAdminResult(true, "Consultation transferred to admin.");
    }
}
