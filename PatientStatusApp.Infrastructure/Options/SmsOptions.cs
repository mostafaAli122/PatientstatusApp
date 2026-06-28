namespace PatientStatusApp.Infrastructure.Options;

public sealed class SmsOptions
{
    public const string SectionName = "Sms";

    /// <summary>Endpoint of the internal SMS gateway exposed via the legacy Patients WCF service.</summary>
    public string GatewayEndpoint { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;
}
