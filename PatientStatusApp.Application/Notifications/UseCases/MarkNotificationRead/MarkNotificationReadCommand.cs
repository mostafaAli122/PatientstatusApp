namespace PatientStatusApp.Application.Notifications.UseCases.MarkNotificationRead;

public sealed record MarkNotificationReadCommand(int RecipientId, int DoctorUserId);
