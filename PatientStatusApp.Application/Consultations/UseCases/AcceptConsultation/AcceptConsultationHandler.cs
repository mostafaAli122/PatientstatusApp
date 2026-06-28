using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Common;
using PatientStatusApp.Domain.Consultations;

namespace PatientStatusApp.Application.Consultations.UseCases.AcceptConsultation;

public sealed class AcceptConsultationHandler(
    IConsultationReadRepository readRepository,
    IConsultationWorkflowService workflowService,
    IVideoSessionService videoSessionService,
    INotificationService notificationService)
{
    public async Task<AcceptConsultationResult> HandleAsync(AcceptConsultationCommand command, CancellationToken cancellationToken)
    {
        var request = await readRepository.GetByVcIdAsync(command.VcId, command.ProjectId, cancellationToken);
        if (request is null)
        {
            return new AcceptConsultationResult(false, "Consultation request not found.", null, null, null);
        }

        if (request.Status == CallStatus.TransferToDispatcher)
        {
            return new AcceptConsultationResult(false, "Request already transferred to dispatcher.", null, null, null);
        }

        if (!string.IsNullOrWhiteSpace(request.AcceptedBy) && !string.Equals(request.AcceptedBy, command.DoctorUserId, StringComparison.Ordinal))
        {
            return new AcceptConsultationResult(false, "Request already accepted by another doctor.", null, null, null);
        }

        var acceptResult = await workflowService.TryAcceptAsync(command.VcId, command.DoctorUserId, command.ProjectId, cancellationToken);
        if (!acceptResult.IsSuccess)
        {
            return new AcceptConsultationResult(false, acceptResult.Message, null, null, null);
        }

        var session = await videoSessionService.CreateAsync(request, command.DoctorUserId, command.DoctorName, cancellationToken);
        await workflowService.SaveVideoSessionAsync(command.VcId, request.PatientId, request.AppointmentNo, session, cancellationToken);
        await notificationService.NotifyPatientCallStartedAsync(request, session, command.DoctorName, command.SourceId, cancellationToken);

        if (command.IsRecall)
        {
            await workflowService.LogStatusAsync(command.VcId, command.DoctorUserId, CallStatus.AcceptByDoctor, "Recall", cancellationToken);
        }

        return new AcceptConsultationResult(true, "Consultation accepted.", session.SessionId, session.DoctorToken, session.PatientToken);
    }
}
