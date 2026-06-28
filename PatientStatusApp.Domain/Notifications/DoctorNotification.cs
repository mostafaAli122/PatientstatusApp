namespace PatientStatusApp.Domain.Notifications;

public sealed record DoctorNotification(
    int RecipientId,
    int NotificationId,
    string Title,
    string NoticeMessage,
    string CreatedByName,
    DateTime CreatedAt,
    bool IsRead,
    DateTime? ReadAt);
