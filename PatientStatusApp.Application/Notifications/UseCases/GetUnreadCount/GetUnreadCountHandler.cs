using PatientStatusApp.Application.Notifications.Contracts;

namespace PatientStatusApp.Application.Notifications.UseCases.GetUnreadCount;

public sealed class GetUnreadCountHandler(INotificationCenterRepository repository)
{
    public Task<int> HandleAsync(GetUnreadCountQuery query, CancellationToken cancellationToken)
    {
        if (query.DoctorUserId <= 0)
            throw new ArgumentException("DoctorUserId must be greater than zero.");

        return repository.GetUnreadCountAsync(query.DoctorUserId, cancellationToken);
    }
}
