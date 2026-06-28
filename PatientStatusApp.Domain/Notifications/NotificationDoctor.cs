namespace PatientStatusApp.Domain.Notifications;

public sealed record NotificationDoctor(
	int DoctorUserId,
	string DoctorName,
	string Specialty);
