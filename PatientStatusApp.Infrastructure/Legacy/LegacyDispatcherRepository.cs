using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;
using System.Data;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class DispatcherPatient
{
    public int VcId { get; init; }
    public string PatientId { get; init; } = string.Empty;
    public string PatientName { get; init; } = string.Empty;
    public int Age { get; init; }
    public string ArrivalTime { get; init; } = string.Empty;
    public int CallStatus { get; init; }
    public string ClinicName { get; init; } = string.Empty;
    public int LostMinutes { get; init; }
    public bool IsPharmacy { get; init; }
    public bool IsFromVida { get; init; }
    public string MobileNumber { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Type => IsFromVida ? "Schedule" : (IsPharmacy ? "Pharmacy" : "Normal");
    public string StatusLabel => CallStatus switch
    {
        1 => "Pending",
        11 => "Assign to Doctor",
        13 => "From Doctor",
        16 => "Call Completed",
        19 => "LiveCare Booking",
        20 => "With Dispatcher",
        _ => "Unknown"
    };
    public string RowClass => CallStatus == 13 ? "redrow" : (IsPharmacy || Amount == 0 ? "warningrow" : "greenrow");
}

public sealed class LegacyDispatcherRepository(
    IDapperCommandExecutor dapper,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions,
    ILogger<LegacyDispatcherRepository> logger)
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public async Task<IReadOnlyList<DispatcherPatient>> GetPendingAsync(string userName, int projectId, CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<PendingRow>(
                _procedures.GetPendingForDispatcher,
                new { UserName = userName, ProjectID = projectId, Channel = 1 },
                cancellationToken);

            return rows.Select(r => r.ToDispatcherPatient()).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load dispatcher pending patients.");
            throw;
        }
    }

    public async Task<IReadOnlyList<DispatcherPatient>> GetRescheduleAsync(int projectId, CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<RescheduleRow>(
                _procedures.GetDispatcherReschedule,
                new { UserID = 0, ProjectID = projectId, TokenID = "@dm!n", Channel = 1 },
                cancellationToken);

            return rows.Select(r => r.ToDispatcherPatient()).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load dispatcher reschedule patients.");
            throw;
        }
    }

    public async Task UpdateCallStatusAsync(int vcId, string actorUserId, int callStatus, int projectId, CancellationToken cancellationToken)
    {
        await dapper.ExecuteAsync(
            _procedures.UpdateCallStatus,
            new { VC_ID = vcId, UserID = actorUserId, CallStatus = callStatus, ProjectID = projectId },
            cancellationToken);
    }

    public async Task InsertCallStatusLogAsync(int vcId, string actorUserId, int callStatus, CancellationToken cancellationToken)
    {
        await dapper.ExecuteAsync(
            _procedures.InsertCallStatusLog,
            new { VC_ID = vcId, UserID = actorUserId, CallStatus = callStatus },
            cancellationToken);
    }

    private sealed class PendingRow
    {
        public int VC_ID { get; init; }
        public string? PatientID { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public int Age { get; init; }
        public string ArrivalTime { get; init; } = string.Empty;
        public DateTime ArrivalTimeD { get; init; }
        public short CallStatus { get; init; }
        public string? ClinicName { get; init; }
        public string? MobileNumber { get; init; }
        public bool IsPharmacy { get; init; }
        public bool IsFromVida { get; init; }
        public decimal Amount { get; init; }

        public DispatcherPatient ToDispatcherPatient() => new()
        {
            VcId = VC_ID,
            PatientId = PatientID ?? string.Empty,
            PatientName = PatientName,
            Age = Age,
            ArrivalTime = ArrivalTimeD != default ? ArrivalTimeD.ToString("yyyy-MM-dd HH:mm") : ArrivalTime,
            CallStatus = CallStatus,
            ClinicName = ClinicName ?? string.Empty,
            LostMinutes = ArrivalTimeD != default ? (int)Math.Floor(DateTime.Now.Subtract(ArrivalTimeD).TotalMinutes) : 0,
            IsPharmacy = IsPharmacy,
            IsFromVida = IsFromVida,
            MobileNumber = MobileNumber ?? string.Empty,
            Amount = Amount
        };
    }

    private sealed class RescheduleRow
    {
        public int? VC_ID { get; init; }
        public int? PatientID { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public DateTime? DateOfBirth { get; init; }
        public DateTime? ArrivalTime { get; init; }
        public short? CallStatus { get; init; }
        public string? ServiceName { get; init; }
        public string? MobileNumber { get; init; }
        public bool? IsPharmacy { get; init; }
        public bool? IsFromVID { get; init; }
        public decimal? Amount { get; init; }
        public int? ServiceID { get; init; }

        public DispatcherPatient ToDispatcherPatient()
        {
            var arrivalTime = ArrivalTime ?? DateTime.Now;
            var age = DateOfBirth.HasValue
                ? (int)Math.Floor((DateTime.Today - DateOfBirth.Value.Date).TotalDays / 365.25)
                : 0;

            return new()
            {
                VcId = VC_ID ?? 0,
                PatientId = PatientID?.ToString() ?? string.Empty,
                PatientName = PatientName,
                Age = age,
                ArrivalTime = arrivalTime.ToString("yyyy-MM-dd HH:mm"),
                CallStatus = CallStatus ?? 0,
                ClinicName = ServiceName ?? string.Empty,
                LostMinutes = (int)Math.Floor(DateTime.Now.Subtract(arrivalTime).TotalMinutes),
                IsPharmacy = IsPharmacy ?? false,
                IsFromVida = IsFromVID ?? false,
                MobileNumber = MobileNumber ?? string.Empty,
                Amount = Amount ?? 0
            };
        }
    }
}
