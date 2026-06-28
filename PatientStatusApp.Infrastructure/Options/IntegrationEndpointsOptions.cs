namespace PatientStatusApp.Infrastructure.Options;

public sealed class IntegrationEndpointsOptions
{
    public const string SectionName = "IntegrationEndpoints";

    public string DashboardServicesEndpoint { get; set; } = string.Empty;

    public string PatientServicesEndpoint { get; set; } = string.Empty;

    public string HmgFcmUrl { get; set; } = string.Empty;

    public string SessionUrl { get; set; } = string.Empty;

    public string TokenUrl { get; set; } = string.Empty;
}
