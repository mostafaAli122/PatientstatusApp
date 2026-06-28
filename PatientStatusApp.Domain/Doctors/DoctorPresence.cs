namespace PatientStatusApp.Domain.Doctors;

/// <summary>
/// Represents the live presence of a doctor in the system.
/// </summary>
public sealed record DoctorPresence(
    string UserId,
    int DoctorId,
    int ProjectId,
    DoctorStatus Status,
    DateTime UpdatedAt);
