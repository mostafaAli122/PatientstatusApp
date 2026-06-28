namespace PatientStatusApp.Infrastructure.Options;

public sealed class NotificationOptions
{
    public const string SectionName = "Notification";

    /// <summary>Internal HMG FCM/VoIP push notification server URL.</summary>
    public string FcmUrl { get; set; } = string.Empty;

    /// <summary>Shared secret token for the HMG FCM server.</summary>
    public string FcmSecretKey { get; set; } = string.Empty;

    /// <summary>Delay between VoIP retry attempts in milliseconds.</summary>
    public int VoipRetryDelayMs { get; set; } = 5000;

    /// <summary>Maximum window (seconds) to keep retrying a VoIP call before sending a missed-call notification.</summary>
    public int VoipTimeoutSeconds { get; set; } = 50;
}
