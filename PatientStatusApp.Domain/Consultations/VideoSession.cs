namespace PatientStatusApp.Domain.Consultations;

public sealed record VideoSession(string SessionId, string PatientToken, string DoctorToken, bool IsZoom, bool IsTwilio);
