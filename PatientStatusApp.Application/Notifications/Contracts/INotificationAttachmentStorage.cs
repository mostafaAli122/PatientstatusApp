using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.Contracts;

public interface INotificationAttachmentStorage
{
    Task SaveAsync(int notificationId, IReadOnlyList<UploadedNotificationAttachment> files, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationAttachmentMetadata>> GetMetadataAsync(int notificationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationAttachmentContent>> GetContentsAsync(int notificationId, CancellationToken cancellationToken);
}
