namespace PatientStatusApp.Infrastructure.Options;

public sealed class VideoProviderOptions
{
    public const string SectionName = "VideoProvider";

    public bool EnableTwilio { get; set; }

    public bool EnableZoom { get; set; }

    public string DefaultProvider { get; set; } = "OpenTok";

    public string ApiKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;
}
