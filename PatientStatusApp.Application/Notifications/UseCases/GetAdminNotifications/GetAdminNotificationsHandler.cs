using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.GetAdminNotifications;

public sealed class GetAdminNotificationsHandler(INotificationCenterRepository repository)
{
    public Task<IReadOnlyList<AdminNotification>> HandleAsync(CancellationToken cancellationToken)
    {
        return repository.GetAdminNotificationsAsync(cancellationToken);
    }
}
