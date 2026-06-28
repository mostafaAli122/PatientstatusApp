using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.GetDoctorNotifications;

public sealed class GetDoctorNotificationsHandler(INotificationCenterRepository repository)
{
    public Task<IReadOnlyList<DoctorNotification>> HandleAsync(GetDoctorNotificationsQuery query, CancellationToken cancellationToken)
    {
        if (query.DoctorUserId <= 0)
            throw new ArgumentException("DoctorUserId must be greater than zero.");

        return repository.GetDoctorNotificationsAsync(query.DoctorUserId, cancellationToken);
    }
}
