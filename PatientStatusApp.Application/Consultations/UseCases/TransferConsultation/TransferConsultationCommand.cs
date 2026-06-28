namespace PatientStatusApp.Application.Consultations.UseCases.TransferConsultation;

public sealed record TransferConsultationCommand(
    int VcId,
    int TargetServiceId,
    int OriginClinicId,
    string ActorDoctorId,
    int ProjectId,
    string? Notes);
