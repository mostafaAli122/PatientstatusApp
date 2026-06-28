using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PatientStatusApp.Api.Contracts;
using PatientStatusApp.Application;
using PatientStatusApp.Infrastructure.Legacy;
using PatientStatusApp.Application.Consultations.UseCases.AcceptConsultation;
using PatientStatusApp.Application.Consultations.UseCases.CompleteConsultation;
using PatientStatusApp.Application.Consultations.UseCases.GetConsultation;
using PatientStatusApp.Application.Consultations.UseCases.GetPendingConsultations;
using PatientStatusApp.Application.Consultations.UseCases.SendSms;
using PatientStatusApp.Application.Consultations.UseCases.TrackSession;
using PatientStatusApp.Application.Consultations.UseCases.TransferConsultation;
using PatientStatusApp.Application.Consultations.UseCases.TransferToAdmin;
using PatientStatusApp.Application.Doctors.UseCases.UpdatePresence;
using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Application.Notifications.UseCases.GetAdminNotifications;
using PatientStatusApp.Application.Notifications.UseCases.GetActiveDoctors;
using PatientStatusApp.Application.Notifications.UseCases.GetDoctorNotifications;
using PatientStatusApp.Application.Notifications.UseCases.GetNotificationReadReceipts;
using PatientStatusApp.Application.Notifications.UseCases.GetUnreadCount;
using PatientStatusApp.Application.Notifications.UseCases.MarkAllNotificationsRead;
using PatientStatusApp.Application.Notifications.UseCases.MarkNotificationRead;
using PatientStatusApp.Application.Notifications.UseCases.SendNotification;
using PatientStatusApp.Domain.Notifications;
using PatientStatusApp.Infrastructure;
using Scalar.AspNetCore;
using System.IO.Compression;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────
// OpenAPI / Scalar
// ──────────────────────────────────────────────────────────
builder.Services.AddOpenApi();

// ──────────────────────────────────────────────────────────
// CORS — allow the Angular dev server; tighten per environment
// ──────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins(
                builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
                ?? ["http://localhost:4200"])
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// ──────────────────────────────────────────────────────────
// Authentication — JWT Bearer
// ──────────────────────────────────────────────────────────
var jwtKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = builder.Configuration["Jwt:Issuer"],
            ValidAudience            = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ──────────────────────────────────────────────────────────
// ProblemDetails — RFC 9457 structured error responses
// ──────────────────────────────────────────────────────────
builder.Services.AddProblemDetails();

// ──────────────────────────────────────────────────────────
// Health checks
// ──────────────────────────────────────────────────────────
builder.Services.AddHealthChecks();

// ──────────────────────────────────────────────────────────
// Application + Infrastructure
// ──────────────────────────────────────────────────────────
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// ──────────────────────────────────────────────────────────
var app = builder.Build();
// ──────────────────────────────────────────────────────────

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Scalar interactive docs at /scalar/v1
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");

// ──────────────────────────────────────────────────────────
// Authentication endpoints
// ──────────────────────────────────────────────────────────
app.MapPost("/api/auth/login", (LoginRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new { isAuthenticated = false, message = "UserId and password are required." });
    }

    // Temporary bootstrap login for migration period.
    // Replace with IAM/SSO integration and proper credential validation.
    var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{request.UserId}:{DateTime.UtcNow:O}"));
    return Results.Ok(new
    {
        isAuthenticated = true,
        token,
        userId = request.UserId,
        doctorId = request.DoctorId ?? 0,
        fullName = request.FullName ?? request.UserId,
        projectId = request.ProjectId,
        projectName = request.ProjectName,
        sourceId = request.SourceId
    });
})
.AllowAnonymous()
.WithName("Login")
.WithSummary("Temporary login endpoint for Angular migration bootstrap.");

// ──────────────────────────────────────────────────────────
// Admin authentication endpoint
// ──────────────────────────────────────────────────────────
app.MapPost("/api/auth/admin-login", async (
    AdminLoginRequest request,
    LegacyAdminAuthRepository adminAuth,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
        return Results.BadRequest(new { isAuthenticated = false, message = "UserId and password are required." });

    var result = await adminAuth.AuthenticateAsync(request.UserId, request.Password, ct);
    if (!result.IsAuthenticated)
        return Results.Unauthorized();

    // Return admin identity with roles
    return Results.Ok(new
    {
        isAuthenticated = true,
        userId = result.Admin!.UserID.ToString(),
        userName = result.Admin.UserName,
        name = result.Admin.Name,
        adminId = result.Admin.ID,
        roles = result.Roles.Select(r => new { r.RoleID, r.RoleName }).ToArray()
    });
})
.AllowAnonymous()
.WithName("AdminLogin")
.WithSummary("Authenticates an admin user using the legacy PatientER_SelectAdmin stored procedure.");

// ──────────────────────────────────────────────────────────
// Consultation endpoints
// ──────────────────────────────────────────────────────────
var consultations = app.MapGroup("/api/consultations").RequireAuthorization();

consultations.MapGet("/pending", async (
    string doctorUserId,
    int projectId,
    int sourceId,
    GetPendingConsultationsHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.HandleAsync(new GetPendingConsultationsQuery(doctorUserId, projectId, sourceId), ct);
    return Results.Ok(result);
})
.WithName("GetPendingConsultations")
.WithSummary("Returns all pending consultation requests for the authenticated doctor.");

consultations.MapGet("/{vcId:int}", async (
    int vcId,
    int projectId,
    GetConsultationHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.HandleAsync(new GetConsultationQuery(vcId, projectId), ct);
    return result is null ? Results.NotFound() : Results.Ok(result);
})
.WithName("GetConsultation")
.WithSummary("Returns a single consultation request by virtual-call ID.");

consultations.MapPost("/{vcId:int}/accept", async (
    int vcId,
    AcceptConsultationRequest request,
    AcceptConsultationHandler handler,
    CancellationToken ct) =>
{
    var command = new AcceptConsultationCommand(
        vcId,
        request.DoctorUserId,
        request.DoctorId,
        request.DoctorName,
        request.ProjectId,
        request.ProjectName,
        request.SourceId,
        request.IsRecall,
        request.CreatedBy);

    var result = await handler.HandleAsync(command, ct);
    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
})
.WithName("AcceptConsultation")
.WithSummary("Doctor accepts a pending consultation request and initiates the video session.");

consultations.MapPost("/{vcId:int}/complete", async (
    int vcId,
    CompleteConsultationRequest request,
    CompleteConsultationHandler handler,
    CancellationToken ct) =>
{
    var command = new CompleteConsultationCommand(
        vcId,
        request.AcceptedBy,
        request.ProjectId,
        request.AppointmentNo,
        request.PatientId,
        request.ClientRequestId,
        request.IsFollowUp,
        request.IsFromVida);

    var result = await handler.HandleAsync(command, ct);
    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
})
.WithName("CompleteConsultation")
.WithSummary("Marks a consultation as completed and triggers patient charging.");

consultations.MapPost("/{vcId:int}/transfer-to-admin", async (
    int vcId,
    TransferToAdminRequest request,
    TransferToAdminHandler handler,
    CancellationToken ct) =>
{
    var command = new TransferToAdminCommand(vcId, request.ActorUserId, request.ProjectId, request.Notes);
    var result = await handler.HandleAsync(command, ct);
    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
})
.WithName("TransferToAdmin")
.WithSummary("Escalates a consultation to the admin dispatcher.");

consultations.MapPost("/{vcId:int}/transfer", async (
    int vcId,
    TransferConsultationRequest request,
    TransferConsultationHandler handler,
    CancellationToken ct) =>
{
    var command = new TransferConsultationCommand(
        vcId,
        request.TargetServiceId,
        request.OriginClinicId,
        request.ActorDoctorId,
        request.ProjectId,
        request.Notes);

    var result = await handler.HandleAsync(command, ct);
    return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
})
.WithName("TransferConsultation")
.WithSummary("Transfers a patient to another clinic/service (validates fees first).");

consultations.MapPost("/{vcId:int}/track-session", async (
    int vcId,
    TrackSessionRequest request,
    TrackSessionHandler handler,
    CancellationToken ct) =>
{
    await handler.HandleAsync(new TrackSessionCommand(vcId, request.SessionId, request.IsEnd), ct);
    return Results.NoContent();
})
.WithName("TrackSession")
.WithSummary("Records a video session tracking event (start or end).");

consultations.MapPost("/sms", async (
    SendSmsRequest request,
    SendSmsHandler handler,
    CancellationToken ct) =>
{
    var sent = await handler.HandleAsync(
        new SendSmsCommand(request.MobileNumber, request.Language, request.Message ?? string.Empty),
        ct);

    return sent ? Results.Ok(new { sent = true }) : Results.StatusCode(502);
})
.WithName("SendSms")
.WithSummary("Sends an SMS reminder to a patient.");

// ──────────────────────────────────────────────────────────
// Doctor endpoints
// ──────────────────────────────────────────────────────────
var doctors = app.MapGroup("/api/doctors").RequireAuthorization();

doctors.MapPost("/presence", async (
    UpdateDoctorPresenceRequest request,
    UpdatePresenceHandler handler,
    CancellationToken ct) =>
{
    var command = new UpdatePresenceCommand(request.UserId, request.DoctorId, request.ProjectId, request.Status);
    var ok = await handler.HandleAsync(command, ct);
    return ok ? Results.NoContent() : Results.BadRequest("Could not update doctor presence.");
})
.WithName("UpdateDoctorPresence")
.WithSummary("Updates a doctor's online/offline/idle presence status.");

// ──────────────────────────────────────────────────────────
// Notification Center endpoints
// ──────────────────────────────────────────────────────────
var notifications = app.MapGroup("/api/notifications").RequireAuthorization();

notifications.MapPost(string.Empty, async (
    HttpRequest request,
    SendNotificationHandler handler,
    INotificationAttachmentStorage attachmentStorage,
    CancellationToken ct) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest(new { message = "Content type must be multipart/form-data." });
    }

    var form = await request.ReadFormAsync(ct);

    var title = form["title"].ToString();
    var noticeMessage = form["noticeMessage"].ToString();
    var createdByName = form["createdByName"].ToString();
    var doctorUserIds = form["doctorUserIds"].ToString();

    if (!int.TryParse(form["createdByUserId"].ToString(), out var createdByUserId) || createdByUserId <= 0)
    {
        return Results.BadRequest(new { message = "createdByUserId is required and must be a positive integer." });
    }

    if (!int.TryParse(form["sendType"].ToString(), out var sendTypeValue) || (sendTypeValue != 1 && sendTypeValue != 2))
    {
        return Results.BadRequest(new { message = "sendType must be 1 (all doctors) or 2 (specific doctors)." });
    }

    var sendType = sendTypeValue == 2 ? NotificationSendType.SpecificDoctors : NotificationSendType.AllDoctors;

    var notificationId = await handler.HandleAsync(
        new SendNotificationCommand(
            title,
            noticeMessage,
            sendType,
            createdByUserId,
            string.IsNullOrWhiteSpace(createdByName) ? "System" : createdByName,
            string.IsNullOrWhiteSpace(doctorUserIds) ? null : doctorUserIds),
        ct);

    var uploads = new List<UploadedNotificationAttachment>();
    foreach (var file in form.Files)
    {
        if (file.Length <= 0)
        {
            continue;
        }

        await using var stream = new MemoryStream();
        await file.CopyToAsync(stream, ct);
        uploads.Add(new UploadedNotificationAttachment(
            file.FileName,
            string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            stream.ToArray()));
    }

    if (uploads.Count > 0)
    {
        await attachmentStorage.SaveAsync(notificationId, uploads, ct);
    }

    return Results.Created($"/api/notifications/{notificationId}", new { notificationId });
})
.WithName("CreateNotification")
.WithSummary("Creates a doctor notification and optionally uploads one or more attachments.");

notifications.MapGet("/admin", async (
    GetAdminNotificationsHandler handler,
    INotificationAttachmentStorage attachmentStorage,
    CancellationToken ct) =>
{
    var rows = await handler.HandleAsync(ct);

    var items = await Task.WhenAll(rows.Select(async row =>
    {
        var attachments = await attachmentStorage.GetMetadataAsync(row.NotificationId, ct);
        var names = attachments.Select(x => x.FileName).ToList();

        return new
        {
            row.NotificationId,
            row.Title,
            row.NoticeMessage,
            SendType = (int)row.SendType,
            row.CreatedByName,
            row.CreatedAt,
            row.TotalRecipients,
            row.ReadCount,
            HasAttachment = names.Count > 0,
            AttachmentCount = names.Count,
            AttachmentFileNames = names
        };
    }));

    return Results.Ok(items);
})
.WithName("GetAdminNotifications")
.WithSummary("Returns notifications for admin view with recipients/read statistics and attachment metadata.");

notifications.MapGet("/admin/doctors", async (
    GetActiveDoctorsHandler handler,
    CancellationToken ct) =>
{
    var doctors = await handler.HandleAsync(ct);
    return Results.Ok(doctors);
})
.WithName("GetActiveDoctorsForNotifications")
.WithSummary("Returns active doctors list for sending notification to specific doctors.");

notifications.MapGet("/doctor", async (
    int doctorUserId,
    GetDoctorNotificationsHandler handler,
    INotificationAttachmentStorage attachmentStorage,
    CancellationToken ct) =>
{
    var rows = await handler.HandleAsync(new GetDoctorNotificationsQuery(doctorUserId), ct);

    var items = await Task.WhenAll(rows.Select(async row =>
    {
        var attachments = await attachmentStorage.GetMetadataAsync(row.NotificationId, ct);
        var names = attachments.Select(x => x.FileName).ToList();

        return new
        {
            row.RecipientId,
            row.NotificationId,
            row.Title,
            row.NoticeMessage,
            row.CreatedByName,
            row.CreatedAt,
            row.IsRead,
            row.ReadAt,
            HasAttachment = names.Count > 0,
            AttachmentCount = names.Count,
            AttachmentFileNames = names
        };
    }));

    return Results.Ok(items);
})
.WithName("GetDoctorNotifications")
.WithSummary("Returns doctor inbox notifications with read status and attachment metadata.");

notifications.MapGet("/doctor/unread-count", async (
    int doctorUserId,
    GetUnreadCountHandler handler,
    CancellationToken ct) =>
{
    var unreadCount = await handler.HandleAsync(new GetUnreadCountQuery(doctorUserId), ct);
    return Results.Ok(new { unreadCount });
})
.WithName("GetUnreadNotificationCount")
.WithSummary("Returns unread notification count for a doctor.");

notifications.MapPost("/doctor/{recipientId:int}/read", async (
    int recipientId,
    MarkNotificationReadRequest request,
    MarkNotificationReadHandler handler,
    CancellationToken ct) =>
{
    await handler.HandleAsync(new MarkNotificationReadCommand(recipientId, request.DoctorUserId), ct);
    return Results.NoContent();
})
.WithName("MarkNotificationRead")
.WithSummary("Marks a single doctor notification recipient row as read.");

notifications.MapPost("/doctor/read-all", async (
    MarkAllNotificationsReadRequest request,
    MarkAllNotificationsReadHandler handler,
    CancellationToken ct) =>
{
    await handler.HandleAsync(new MarkAllNotificationsReadCommand(request.DoctorUserId), ct);
    return Results.NoContent();
})
.WithName("MarkAllNotificationsRead")
.WithSummary("Marks all doctor notifications as read.");

notifications.MapGet("/{notificationId:int}/attachments", async (
    int notificationId,
    bool isAdmin,
    int? doctorUserId,
    INotificationCenterRepository repository,
    INotificationAttachmentStorage attachmentStorage,
    CancellationToken ct) =>
{
    if (!isAdmin)
    {
        if (doctorUserId is null || doctorUserId <= 0)
        {
            return Results.BadRequest(new { message = "doctorUserId is required for doctor access." });
        }

        var hasAccess = await repository.DoctorHasAccessToNotificationAsync(doctorUserId.Value, notificationId, ct);
        if (!hasAccess)
        {
            return Results.Forbid();
        }
    }

    var attachments = await attachmentStorage.GetMetadataAsync(notificationId, ct);
    return Results.Ok(attachments);
})
.WithName("GetNotificationAttachments")
.WithSummary("Returns attachment metadata for one notification.");

notifications.MapGet("/{notificationId:int}/read-receipts", async (
    int notificationId,
    GetNotificationReadReceiptsHandler handler,
    CancellationToken ct) =>
{
    var receipts = await handler.HandleAsync(new GetNotificationReadReceiptsQuery(notificationId), ct);
    return Results.Ok(receipts);
})
.WithName("GetNotificationReadReceipts")
.WithSummary("Returns seen/read receipt statuses with doctor names for a notification.");

notifications.MapGet("/{notificationId:int}/attachments/download", async (
    int notificationId,
    bool isAdmin,
    int? doctorUserId,
    INotificationCenterRepository repository,
    INotificationAttachmentStorage attachmentStorage,
    CancellationToken ct) =>
{
    if (!isAdmin)
    {
        if (doctorUserId is null || doctorUserId <= 0)
        {
            return Results.BadRequest(new { message = "doctorUserId is required for doctor access." });
        }

        var hasAccess = await repository.DoctorHasAccessToNotificationAsync(doctorUserId.Value, notificationId, ct);
        if (!hasAccess)
        {
            return Results.Forbid();
        }
    }

    var attachments = await attachmentStorage.GetContentsAsync(notificationId, ct);
    if (attachments.Count == 0)
    {
        return Results.NotFound(new { message = "No attachments found." });
    }

    if (attachments.Count == 1)
    {
        var single = attachments[0];
        return Results.File(single.Content, single.ContentType, single.FileName);
    }

    await using var outputStream = new MemoryStream();
    using (var archive = new ZipArchive(outputStream, ZipArchiveMode.Create, true))
    {
        foreach (var attachment in attachments)
        {
            var entry = archive.CreateEntry(attachment.FileName, CompressionLevel.Optimal);
            await using var entryStream = entry.Open();
            await entryStream.WriteAsync(attachment.Content, ct);
        }
    }

    var zipBytes = outputStream.ToArray();
    var zipName = $"Notification_{notificationId}_Attachments.zip";
    return Results.File(zipBytes, "application/zip", zipName);
})
.WithName("DownloadNotificationAttachments")
.WithSummary("Downloads one attachment directly or all attachments as a ZIP when multiple files exist.");

// ──────────────────────────────────────────────────────────
// Dispatcher endpoints
// ──────────────────────────────────────────────────────────
var dispatcher = app.MapGroup("/api/dispatcher").RequireAuthorization();

dispatcher.MapGet("/pending", async (
    string userName,
    int projectId,
    LegacyDispatcherRepository repo,
    CancellationToken ct) =>
{
    var patients = await repo.GetPendingAsync(userName, projectId, ct);
    return Results.Ok(patients);
})
.WithName("GetDispatcherPending")
.WithSummary("Returns pending patients in the dispatcher queue (Normal and Schedule tabs).");

dispatcher.MapGet("/reschedule", async (
    int projectId,
    LegacyDispatcherRepository repo,
    CancellationToken ct) =>
{
    var patients = await repo.GetRescheduleAsync(projectId, ct);
    return Results.Ok(patients);
})
.WithName("GetDispatcherReschedule")
.WithSummary("Returns rescheduled patients in the dispatcher queue.");

dispatcher.MapPost("/{vcId:int}/view", async (
    int vcId,
    DispatcherViewRequest request,
    LegacyDispatcherRepository repo,
    CancellationToken ct) =>
{
    // Mark as WithDispatcher (status 20) and log
    await repo.UpdateCallStatusAsync(vcId, request.ActorUserId, 20, request.ProjectId, ct);
    await repo.InsertCallStatusLogAsync(vcId, request.ActorUserId, 20, ct);
    return Results.NoContent();
})
.WithName("DispatcherView")
.WithSummary("Marks a consultation as being viewed by the dispatcher (status 20 - WithDispatcher).");

dispatcher.MapPost("/{vcId:int}/close", async (
    int vcId,
    DispatcherViewRequest request,
    LegacyDispatcherRepository repo,
    CancellationToken ct) =>
{
    await repo.InsertCallStatusLogAsync(vcId, request.ActorUserId, request.OldStatus ?? 20, ct);
    return Results.NoContent();
})
.WithName("DispatcherClose")
.WithSummary("Closes dispatcher view and restores previous call status.");

app.Run();

public sealed record LoginRequest(
    string UserId,
    string Password,
    int ProjectId,
    int SourceId,
    int? DoctorId,
    string? FullName,
    string ProjectName = "Patient Status");

public sealed record AdminLoginRequest(string UserId, string Password);
public sealed record DispatcherViewRequest(string ActorUserId, int ProjectId, int? OldStatus);
public sealed record MarkNotificationReadRequest(int DoctorUserId);
public sealed record MarkAllNotificationsReadRequest(int DoctorUserId);

