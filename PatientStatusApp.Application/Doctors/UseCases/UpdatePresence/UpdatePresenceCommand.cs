namespace PatientStatusApp.Application.Doctors.UseCases.UpdatePresence;

public sealed record UpdatePresenceCommand(
    string UserId,
    int DoctorId,
    int ProjectId,
    Domain.Doctors.DoctorStatus Status);
