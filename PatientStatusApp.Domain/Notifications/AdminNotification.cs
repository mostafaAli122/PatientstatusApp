namespace PatientStatusApp.Domain.Notifications;

public sealed record AdminNotification(
    int NotificationId,
    string Title,
    string NoticeMessage,
    NotificationSendType SendType,
    string CreatedByName,
    DateTime CreatedAt,
    int TotalRecipients,
    int ReadCount);
