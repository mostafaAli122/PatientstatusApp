using PatientStatusApp.Domain.Doctors;

namespace PatientStatusApp.Api.Contracts;

public sealed record UpdateDoctorPresenceRequest(string UserId, int DoctorId, int ProjectId, DoctorStatus Status);
