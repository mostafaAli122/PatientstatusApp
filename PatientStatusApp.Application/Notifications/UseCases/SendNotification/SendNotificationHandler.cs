using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;

namespace PatientStatusApp.Application.Notifications.UseCases.SendNotification;

public sealed class SendNotificationHandler(INotificationCenterRepository repository)
{
    public async Task<int> HandleAsync(SendNotificationCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("Notification title is required.");

        if (command.Title.Trim().Length > 200)
            throw new ArgumentException("Title must not exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(command.NoticeMessage))
            throw new ArgumentException("Notice message is required.");

        return command.SendType switch
        {
            NotificationSendType.AllDoctors => await repository.SendToAllDoctorsAsync(
                command.Title.Trim(),
                command.NoticeMessage.Trim(),
                command.CreatedByUserId,
                command.CreatedByName,
                cancellationToken),

            NotificationSendType.SpecificDoctors when !string.IsNullOrWhiteSpace(command.DoctorUserIdsCsv) => await repository.SendToSpecificDoctorsAsync(
                command.Title.Trim(),
                command.NoticeMessage.Trim(),
                command.CreatedByUserId,
                command.CreatedByName,
                command.DoctorUserIdsCsv,
                cancellationToken),

            _ => throw new ArgumentException("At least one doctor must be selected when send type is specific doctors.")
        };
    }
}
