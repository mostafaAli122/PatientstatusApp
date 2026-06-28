namespace PatientStatusApp.Domain.Consultations;

public sealed record PendingConsultation(
    int VcId,
    int PatientId,
    string PatientName,
    int ServiceId,
    string ClinicName,
    CallStatus Status,
    bool IsPharmacy,
    DateTime CreatedOn);
