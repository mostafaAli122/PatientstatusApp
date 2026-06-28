namespace PatientStatusApp.Domain.Notifications;

public sealed record NotificationAttachmentContent(
    string FileName,
    string ContentType,
    byte[] Content);
