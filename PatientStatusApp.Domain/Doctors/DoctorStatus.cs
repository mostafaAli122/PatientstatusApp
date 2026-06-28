namespace PatientStatusApp.Domain.Doctors;

public enum DoctorStatus : int
{
    Offline  = 0,
    Online   = 1,
    Idle     = 2,
    OnCall   = 3
}
