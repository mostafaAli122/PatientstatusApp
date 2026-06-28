using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Common;

namespace PatientStatusApp.Infrastructure.Legacy;

/// <summary>
/// Adapter over the legacy Patients SOAP service for SMS dispatch.
/// </summary>
public sealed class LegacySmsService : ISmsService
{
    public Task<Result> SendAsync(string mobileNumber, string language, string message, CancellationToken cancellationToken)
    {
        // TODO: Implement SMS sending via new integration or Dapper if needed
        return Task.FromResult(Result.Success("SMS sent (placeholder)."));
    }
}
