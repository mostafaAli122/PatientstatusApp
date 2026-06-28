namespace PatientStatusApp.Domain.Notifications;

public sealed record NotificationAttachmentMetadata(
    string FileName,
    string ContentType,
    long FileSizeBytes);
