using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Infrastructure.Options;
using System.Data;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class LegacyNotificationCenterRepository(
    ISqlConnectionFactory connectionFactory,
    IDapperCommandExecutor dapper,
    IOptions<LegacyStoredProceduresOptions> proceduresOptions,
    ILogger<LegacyNotificationCenterRepository> logger) : INotificationCenterRepository
{
    private readonly LegacyStoredProceduresOptions _procedures = proceduresOptions.Value;

    public async Task<int> SendToAllDoctorsAsync(string title, string noticeMessage, int createdByUserId, string createdByName, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            var cmd = new CommandDefinition(
                _procedures.SendNotificationToAllDoctors,
                new
                {
                    Title = title,
                    NoticeMessage = noticeMessage,
                    CreatedByUserID = createdByUserId,
                    CreatedByName = createdByName
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var id = await connection.ExecuteScalarAsync<int>(cmd);
            return id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send notification to all doctors.");
            throw;
        }
    }

    public async Task<int> SendToSpecificDoctorsAsync(string title, string noticeMessage, int createdByUserId, string createdByName, string doctorUserIdsCsv, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            var cmd = new CommandDefinition(
                _procedures.SendNotificationToSpecificDoctors,
                new
                {
                    Title = title,
                    NoticeMessage = noticeMessage,
                    CreatedByUserID = createdByUserId,
                    CreatedByName = createdByName,
                    DoctorUserIDs = doctorUserIdsCsv
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var id = await connection.ExecuteScalarAsync<int>(cmd);
            return id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send notification to specific doctors. DoctorUserIDs={DoctorUserIDs}", doctorUserIdsCsv);
            throw;
        }
    }

    public async Task<IReadOnlyList<AdminNotification>> GetAdminNotificationsAsync(CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<AdminNotificationRow>(_procedures.GetAllNotifications, null, cancellationToken);
            return rows.Select(MapAdminNotification).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get admin notifications.");
            throw;
        }
    }

    public async Task<IReadOnlyList<NotificationDoctor>> GetActiveDoctorsAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            const string sql = @"
DECLARE @specialtyExpr NVARCHAR(400) = N'''General''';

IF COL_LENGTH('dbo.PatientER_DoctorClinc', 'ServiceName') IS NOT NULL
    SET @specialtyExpr = N'COALESCE(NULLIF(LTRIM(RTRIM(ServiceName)), ''''), ''General'')';
ELSE IF COL_LENGTH('dbo.PatientER_DoctorClinc', 'ClinicName') IS NOT NULL
    SET @specialtyExpr = N'COALESCE(NULLIF(LTRIM(RTRIM(ClinicName)), ''''), ''General'')';
ELSE IF COL_LENGTH('dbo.PatientER_DoctorClinc', 'SpecialtyName') IS NOT NULL
    SET @specialtyExpr = N'COALESCE(NULLIF(LTRIM(RTRIM(SpecialtyName)), ''''), ''General'')';
ELSE IF COL_LENGTH('dbo.PatientER_DoctorClinc', 'ServiceDesc') IS NOT NULL
    SET @specialtyExpr = N'COALESCE(NULLIF(LTRIM(RTRIM(ServiceDesc)), ''''), ''General'')';

DECLARE @sql NVARCHAR(MAX) = N'
SELECT
    DoctorID AS DoctorUserId,
    MIN(DoctorName) AS DoctorName,
    MIN(' + @specialtyExpr + N') AS Specialty
FROM dbo.PatientER_DoctorClinc
WHERE IsActive = 1
GROUP BY DoctorID
ORDER BY DoctorName;';

EXEC sp_executesql @sql;";

            var cmd = new CommandDefinition(
                sql,
                commandType: CommandType.Text,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync<DoctorRow>(cmd);
            return rows
                .Where(x => x.DoctorUserId > 0 && !string.IsNullOrWhiteSpace(x.DoctorName))
                .Select(x => new NotificationDoctor(
                    x.DoctorUserId,
                    x.DoctorName!,
                    string.IsNullOrWhiteSpace(x.Specialty) ? "General" : x.Specialty!))
                .ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get active doctors for notifications.");
            throw;
        }
    }

    public async Task<IReadOnlyList<NotificationReadReceipt>> GetReadReceiptsAsync(int notificationId, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            const string sql = @"
SELECT
    r.DoctorUserID AS DoctorUserId,
    COALESCE(NULLIF(LTRIM(RTRIM(MIN(dc.DoctorName))), ''), CONCAT('Doctor #', r.DoctorUserID)) AS DoctorName,
    CAST(r.IsRead AS bit) AS IsRead,
    r.ReadAt
FROM dbo.DoctorNotificationRecipients r
LEFT JOIN dbo.PatientER_DoctorClinc dc
    ON dc.DoctorID = r.DoctorUserID
WHERE r.NotificationID = @NotificationID
GROUP BY r.DoctorUserID, r.IsRead, r.ReadAt
ORDER BY
    CASE WHEN r.IsRead = 1 THEN 0 ELSE 1 END,
    COALESCE(NULLIF(LTRIM(RTRIM(MIN(dc.DoctorName))), ''), CONCAT('Doctor #', r.DoctorUserID));";

            var cmd = new CommandDefinition(
                sql,
                new { NotificationID = notificationId },
                commandType: CommandType.Text,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync<ReadReceiptRow>(cmd);
            return rows
                .Select(x => new NotificationReadReceipt(x.DoctorUserId, x.DoctorName ?? string.Empty, x.IsRead, x.ReadAt))
                .ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get read receipts for NotificationID={NotificationID}", notificationId);
            throw;
        }
    }

    public async Task<IReadOnlyList<DoctorNotification>> GetDoctorNotificationsAsync(int doctorUserId, CancellationToken cancellationToken)
    {
        try
        {
            var rows = await dapper.QueryAsync<DoctorNotificationRow>(
                _procedures.GetDoctorNotifications,
                new { DoctorUserID = doctorUserId },
                cancellationToken);

            return rows.Select(MapDoctorNotification).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get doctor notifications for DoctorUserID={DoctorUserID}", doctorUserId);
            throw;
        }
    }

    public async Task<int> GetUnreadCountAsync(int doctorUserId, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            var cmd = new CommandDefinition(
                _procedures.GetUnreadNotificationCount,
                new { DoctorUserID = doctorUserId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var count = await connection.ExecuteScalarAsync<int>(cmd);
            return count;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get unread notification count for DoctorUserID={DoctorUserID}", doctorUserId);
            throw;
        }
    }

    public async Task MarkNotificationReadAsync(int recipientId, int doctorUserId, CancellationToken cancellationToken)
    {
        try
        {
            await dapper.ExecuteAsync(
                _procedures.MarkNotificationRead,
                new { RecipientID = recipientId, DoctorUserID = doctorUserId },
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to mark notification as read. RecipientID={RecipientID}, DoctorUserID={DoctorUserID}", recipientId, doctorUserId);
            throw;
        }
    }

    public async Task MarkAllNotificationsReadAsync(int doctorUserId, CancellationToken cancellationToken)
    {
        try
        {
            await dapper.ExecuteAsync(
                _procedures.MarkAllNotificationsRead,
                new { DoctorUserID = doctorUserId },
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to mark all notifications as read for DoctorUserID={DoctorUserID}", doctorUserId);
            throw;
        }
    }

    public async Task<bool> DoctorHasAccessToNotificationAsync(int doctorUserId, int notificationId, CancellationToken cancellationToken)
    {
        try
        {
            using var connection = connectionFactory.Create();
            const string sql = @"
SELECT CAST(CASE WHEN EXISTS (
    SELECT 1
    FROM dbo.DoctorNotificationRecipients r
    INNER JOIN dbo.DoctorNotifications n ON n.NotificationID = r.NotificationID
    WHERE r.NotificationID = @NotificationID
      AND r.DoctorUserID = @DoctorUserID
      AND n.IsDeleted = 0
) THEN 1 ELSE 0 END AS bit);";

            var cmd = new CommandDefinition(
                sql,
                new { NotificationID = notificationId, DoctorUserID = doctorUserId },
                commandType: CommandType.Text,
                cancellationToken: cancellationToken);

            return await connection.ExecuteScalarAsync<bool>(cmd);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to verify doctor access. DoctorUserID={DoctorUserID}, NotificationID={NotificationID}", doctorUserId, notificationId);
            throw;
        }
    }

    private static AdminNotification MapAdminNotification(AdminNotificationRow row)
        => new(
            row.NotificationID,
            row.Title ?? string.Empty,
            row.NoticeMessage ?? string.Empty,
            row.SendType == 2 ? NotificationSendType.SpecificDoctors : NotificationSendType.AllDoctors,
            row.CreatedByName ?? string.Empty,
            row.CreatedAt,
            row.TotalRecipients,
            row.ReadCount);

    private static DoctorNotification MapDoctorNotification(DoctorNotificationRow row)
        => new(
            row.RecipientID,
            row.NotificationID,
            row.Title ?? string.Empty,
            row.NoticeMessage ?? string.Empty,
            row.CreatedByName ?? string.Empty,
            row.CreatedAt,
            row.IsRead,
            row.ReadAt);

    private sealed class AdminNotificationRow
    {
        public int NotificationID { get; init; }
        public string? Title { get; init; }
        public string? NoticeMessage { get; init; }
        public int SendType { get; init; }
        public string? CreatedByName { get; init; }
        public DateTime CreatedAt { get; init; }
        public int TotalRecipients { get; init; }
        public int ReadCount { get; init; }
    }

    private sealed class DoctorNotificationRow
    {
        public int RecipientID { get; init; }
        public int NotificationID { get; init; }
        public string? Title { get; init; }
        public string? NoticeMessage { get; init; }
        public string? CreatedByName { get; init; }
        public DateTime CreatedAt { get; init; }
        public bool IsRead { get; init; }
        public DateTime? ReadAt { get; init; }
    }

    private sealed class DoctorRow
    {
        public int DoctorUserId { get; init; }
        public string? DoctorName { get; init; }
        public string? Specialty { get; init; }
    }

    private sealed class ReadReceiptRow
    {
        public int DoctorUserId { get; init; }
        public string? DoctorName { get; init; }
        public bool IsRead { get; init; }
        public DateTime? ReadAt { get; init; }
    }
}
