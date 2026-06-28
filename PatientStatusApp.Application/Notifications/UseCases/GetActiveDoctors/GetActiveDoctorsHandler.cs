using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.GetActiveDoctors;

public sealed class GetActiveDoctorsHandler(INotificationCenterRepository repository)
{
    public Task<IReadOnlyList<NotificationDoctor>> HandleAsync(CancellationToken cancellationToken)
    {
        return repository.GetActiveDoctorsAsync(cancellationToken);
    }
}
