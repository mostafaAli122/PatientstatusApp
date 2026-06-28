using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.SendNotification;

public sealed record SendNotificationCommand(
    string Title,
    string NoticeMessage,
    NotificationSendType SendType,
    int CreatedByUserId,
    string CreatedByName,
    string? DoctorUserIdsCsv);
