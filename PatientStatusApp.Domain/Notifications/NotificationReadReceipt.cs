namespace PatientStatusApp.Domain.Notifications;

public sealed record NotificationReadReceipt(
    int DoctorUserId,
    string DoctorName,
    bool IsRead,
    DateTime? ReadAt);
