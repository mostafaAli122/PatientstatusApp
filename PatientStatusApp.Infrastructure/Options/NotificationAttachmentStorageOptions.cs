namespace PatientStatusApp.Infrastructure.Options;

public sealed class NotificationAttachmentStorageOptions
{
    public const string SectionName = "NotificationAttachments";

    public string RootFolder { get; set; } = "App_Data/NotificationAttachments";

    public int MaxFileSizeMb { get; set; } = 10;
}
