using PatientStatusApp.Application.Consultations.Contracts;

namespace PatientStatusApp.Application.Consultations.UseCases.TransferConsultation;

public sealed class TransferConsultationHandler(ITransferService transferService)
{
    public async Task<TransferConsultationResult> HandleAsync(TransferConsultationCommand command, CancellationToken cancellationToken)
    {
        var result = await transferService.TransferToServiceAsync(
            command.VcId,
            command.TargetServiceId,
            command.OriginClinicId,
            command.ActorDoctorId,
            command.ProjectId,
            command.Notes,
            cancellationToken);

        return result.IsSuccess
            ? new TransferConsultationResult(true, "Consultation transferred to service.")
            : new TransferConsultationResult(false, result.Message);
    }
}
