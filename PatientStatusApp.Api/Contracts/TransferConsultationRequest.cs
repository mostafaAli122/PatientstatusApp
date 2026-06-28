namespace PatientStatusApp.Api.Contracts;

public sealed record TransferConsultationRequest(
    int TargetServiceId,
    int OriginClinicId,
    string ActorDoctorId,
    int ProjectId,
    string? Notes);
