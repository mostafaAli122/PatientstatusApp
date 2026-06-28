namespace PatientStatusApp.Application.Consultations.UseCases.CompleteConsultation;

public sealed record CompleteConsultationCommand(
    int VcId,
    string AcceptedBy,
    int ProjectId,
    string AppointmentNo,
    int PatientId,
    string? ClientRequestId,
    bool IsFollowUp,
    bool IsFromVida);
