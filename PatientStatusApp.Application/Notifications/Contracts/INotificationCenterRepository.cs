using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.Contracts;

public interface INotificationCenterRepository
{
    Task<int> SendToAllDoctorsAsync(string title, string noticeMessage, int createdByUserId, string createdByName, CancellationToken cancellationToken);

    Task<int> SendToSpecificDoctorsAsync(string title, string noticeMessage, int createdByUserId, string createdByName, string doctorUserIdsCsv, CancellationToken cancellationToken);

    Task<IReadOnlyList<AdminNotification>> GetAdminNotificationsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationDoctor>> GetActiveDoctorsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationReadReceipt>> GetReadReceiptsAsync(int notificationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DoctorNotification>> GetDoctorNotificationsAsync(int doctorUserId, CancellationToken cancellationToken);

    Task<int> GetUnreadCountAsync(int doctorUserId, CancellationToken cancellationToken);

    Task MarkNotificationReadAsync(int recipientId, int doctorUserId, CancellationToken cancellationToken);

    Task MarkAllNotificationsReadAsync(int doctorUserId, CancellationToken cancellationToken);

    Task<bool> DoctorHasAccessToNotificationAsync(int doctorUserId, int notificationId, CancellationToken cancellationToken);
}
