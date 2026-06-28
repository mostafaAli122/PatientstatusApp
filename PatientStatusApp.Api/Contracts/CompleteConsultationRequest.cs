namespace PatientStatusApp.Api.Contracts;

public sealed record CompleteConsultationRequest(
    string AcceptedBy,
    int ProjectId,
    string AppointmentNo,
    int PatientId,
    string? ClientRequestId,
    bool IsFollowUp,
    bool IsFromVida);
