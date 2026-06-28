namespace PatientStatusApp.Domain.Consultations;

public sealed record ConsultationRequest(
    int VcId,
    int PatientId,
    string PatientName,
    int ServiceId,
    string ClinicName,
    int ProjectId,
    string? AppointmentNo,
    CallStatus Status,
    string? AcceptedBy,
    string? OpenSessionId,
    string? DeviceToken,
    string PreferredLanguage,
    bool IsFollowUp,
    bool IsFromVida,
    string? ClientRequestId,
    decimal PaidAmount);
