using Microsoft.Extensions.Options;
using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;
using PatientStatusApp.Infrastructure.Options;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class LegacyVideoSessionService(IOptions<VideoProviderOptions> options) : IVideoSessionService
{
    public Task<VideoSession> CreateAsync(ConsultationRequest request, string doctorUserId, string doctorName, CancellationToken cancellationToken)
    {
        var provider = options.Value;
        var sessionId = string.IsNullOrWhiteSpace(request.OpenSessionId)
            ? $"session-{request.VcId}-{DateTime.UtcNow:yyyyMMddHHmmss}"
            : request.OpenSessionId;

        var patientToken = $"patient-token-{request.PatientId}";
        var doctorToken = $"doctor-token-{doctorUserId}";

        return Task.FromResult(new VideoSession(sessionId, patientToken, doctorToken, provider.EnableZoom, provider.EnableTwilio));
    }
}
