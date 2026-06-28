using PatientStatusApp.Application.Notifications.Contracts;

namespace PatientStatusApp.Application.Notifications.UseCases.MarkNotificationRead;

public sealed class MarkNotificationReadHandler(INotificationCenterRepository repository)
{
    public async Task HandleAsync(MarkNotificationReadCommand command, CancellationToken cancellationToken)
    {
        if (command.RecipientId <= 0)
            throw new ArgumentException("RecipientId must be greater than zero.");

        if (command.DoctorUserId <= 0)
            throw new ArgumentException("DoctorUserId must be greater than zero.");

        await repository.MarkNotificationReadAsync(command.RecipientId, command.DoctorUserId, cancellationToken);
    }
}
