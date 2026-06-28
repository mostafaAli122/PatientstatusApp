using PatientStatusApp.Domain.Common;
using PatientStatusApp.Domain.Doctors;

namespace PatientStatusApp.Application.Doctors.Contracts;

public interface IDoctorPresenceService
{
    Task<Result> UpdateStatusAsync(string userId, int doctorId, int projectId, DoctorStatus status, CancellationToken cancellationToken);

    Task<Result> LogActivityAsync(int doctorId, int projectId, DoctorStatus status, CancellationToken cancellationToken);
}
