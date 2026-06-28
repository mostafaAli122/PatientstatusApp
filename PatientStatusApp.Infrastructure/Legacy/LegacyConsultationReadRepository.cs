
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Domain.Consultations;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class LegacyConsultationReadRepository(
    IDapperCommandExecutor dapper,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions,
    ILogger<LegacyConsultationReadRepository> logger) : IConsultationReadRepository
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public Task<IReadOnlyList<PendingConsultation>> GetPendingForDispatcherAsync(int projectId, int sourceId, CancellationToken cancellationToken)
        => GetPendingForDispatcherInternalAsync(projectId, sourceId, cancellationToken);

    private async Task<IReadOnlyList<PendingConsultation>> GetPendingForDispatcherInternalAsync(int projectId, int sourceId, CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<PendingConsultationRow>(
                _procedures.GetPendingForDispatcher,
                new { ProjectID = projectId, SourceID = sourceId },
                cancellationToken);

            return rows.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load pending consultations for dispatcher using procedure {Procedure}.", _procedures.GetPendingForDispatcher);
            throw;
        }
    }

    public Task<ConsultationRequest?> GetByVcIdAsync(int vcId, int projectId, CancellationToken cancellationToken)
        => GetByVcIdInternalAsync(vcId, projectId, cancellationToken);

    public Task<IReadOnlyList<PendingConsultation>> GetPendingAsync(string doctorUserId, int projectId, int sourceId, CancellationToken cancellationToken)
        => GetPendingInternalAsync(doctorUserId, projectId, sourceId, cancellationToken);

    private async Task<ConsultationRequest?> GetByVcIdInternalAsync(int vcId, int projectId, CancellationToken cancellationToken)
    {
        try
        {
            var row = await dapper.QuerySingleOrDefaultAsync<ConsultationRequestRow>(
                _procedures.GetConsultationByVcId,
                new { VC_ID = vcId, ProjectID = projectId },
                cancellationToken);

            return row?.ToDomain();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load consultation by VCID {VcId} using procedure {Procedure}.", vcId, _procedures.GetConsultationByVcId);
            throw;
        }
    }

    private async Task<IReadOnlyList<PendingConsultation>> GetPendingInternalAsync(string doctorUserId, int projectId, int sourceId, CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<PendingConsultationRow>(
                _procedures.GetPendingConsultations,
                new { DoctorID = doctorUserId, ProjectID = projectId, SourceID = sourceId },
                cancellationToken);

            return rows.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load pending consultations for doctor {DoctorUserId} using procedure {Procedure}.", doctorUserId, _procedures.GetPendingConsultations);
            throw;
        }
    }

    private sealed class PendingConsultationRow
    {
        public int VC_ID { get; init; }

        public int PatientID { get; init; }

        public string PatientName { get; init; } = string.Empty;

        public int ServiceID { get; init; }

        public string ClinicName { get; init; } = string.Empty;

        public short CallStatus { get; init; }

        public bool IsPharmacy { get; init; }

        public DateTime CreatedOn { get; init; }

        public PendingConsultation ToDomain()
            => new(
                VC_ID,
                PatientID,
                PatientName,
                ServiceID,
                ClinicName,
                (CallStatus)CallStatus,
                IsPharmacy,
                CreatedOn == default ? DateTime.UtcNow : CreatedOn);
    }

    private sealed class ConsultationRequestRow
    {
        public int VC_ID { get; init; }

        public int PatientID { get; init; }

        public string PatientName { get; init; } = string.Empty;

        public int ServiceID { get; init; }

        public string ClinicName { get; init; } = string.Empty;

        public int ProjectID { get; init; }

        public string? AppointmentNo { get; init; }

        public short CallStatus { get; init; }

        public string? AcceptedBy { get; init; }

        public string? Open_SessionID { get; init; }

        public string? DeviceToken { get; init; }

        public string PreferredLanguage { get; init; } = "en";

        public bool IsFollowUp { get; init; }

        public bool IsFromVida { get; init; }

        public string? ClientRequestID { get; init; }

        public decimal PaidAmount { get; init; }

        public ConsultationRequest ToDomain()
            => new(
                VC_ID,
                PatientID,
                PatientName,
                ServiceID,
                ClinicName,
                ProjectID,
                AppointmentNo,
                (CallStatus)CallStatus,
                AcceptedBy,
                Open_SessionID,
                DeviceToken,
                PreferredLanguage,
                IsFollowUp,
                IsFromVida,
                ClientRequestID,
                PaidAmount);
    }
}
