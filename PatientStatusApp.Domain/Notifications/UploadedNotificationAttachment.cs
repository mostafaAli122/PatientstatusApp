namespace PatientStatusApp.Domain.Notifications;

public sealed record UploadedNotificationAttachment(
    string FileName,
    string ContentType,
    byte[] Content);
