using PatientStatusApp.Application.Notifications.Contracts;

namespace PatientStatusApp.Application.Notifications.UseCases.MarkAllNotificationsRead;

public sealed class MarkAllNotificationsReadHandler(INotificationCenterRepository repository)
{
    public async Task HandleAsync(MarkAllNotificationsReadCommand command, CancellationToken cancellationToken)
    {
        if (command.DoctorUserId <= 0)
            throw new ArgumentException("DoctorUserId must be greater than zero.");

        await repository.MarkAllNotificationsReadAsync(command.DoctorUserId, cancellationToken);
    }
}
