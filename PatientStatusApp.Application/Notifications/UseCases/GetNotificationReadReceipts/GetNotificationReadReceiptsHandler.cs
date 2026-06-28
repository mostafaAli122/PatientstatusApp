using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.GetNotificationReadReceipts;

public sealed class GetNotificationReadReceiptsHandler(INotificationCenterRepository repository)
{
    public Task<IReadOnlyList<NotificationReadReceipt>> HandleAsync(GetNotificationReadReceiptsQuery query, CancellationToken cancellationToken)
    {
        if (query.NotificationId <= 0)
            throw new ArgumentException("NotificationId must be greater than zero.");

        return repository.GetReadReceiptsAsync(query.NotificationId, cancellationToken);
    }
}
