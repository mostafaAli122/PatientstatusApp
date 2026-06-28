using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PatientStatusApp.Infrastructure.Data;
using PatientStatusApp.Application.Consultations.Contracts;
using PatientStatusApp.Application.Doctors.Contracts;
using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Infrastructure.Legacy;
using PatientStatusApp.Infrastructure.Options;

namespace PatientStatusApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind all strongly-typed options — secrets stay in Key Vault or environment variables.
        services.Configure<VideoProviderOptions>(configuration.GetSection(VideoProviderOptions.SectionName));
        services.Configure<IntegrationEndpointsOptions>(configuration.GetSection(IntegrationEndpointsOptions.SectionName));
        services.Configure<LegacyStoredProceduresOptions>(configuration.GetSection(LegacyStoredProceduresOptions.SectionName));
        services.Configure<SmsOptions>(configuration.GetSection(SmsOptions.SectionName));
        services.Configure<NotificationOptions>(configuration.GetSection(NotificationOptions.SectionName));
        services.Configure<NotificationAttachmentStorageOptions>(configuration.GetSection(NotificationAttachmentStorageOptions.SectionName));

        // Dapper data access
        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IDapperCommandExecutor, DapperCommandExecutor>();


        // Consultation infrastructure
        services.AddScoped<IConsultationReadRepository, LegacyConsultationReadRepository>();
        services.AddScoped<IConsultationWorkflowService, LegacyConsultationWorkflowService>();
        services.AddScoped<IVideoSessionService, LegacyVideoSessionService>();
        services.AddScoped<INotificationService, LegacyNotificationService>();
        services.AddScoped<ITransferService, LegacyTransferService>();
        services.AddScoped<ISmsService, LegacySmsService>();

        // Notification center infrastructure
        services.AddScoped<INotificationCenterRepository, LegacyNotificationCenterRepository>();
        services.AddScoped<INotificationAttachmentStorage, FileSystemNotificationAttachmentStorage>();

        // Doctor infrastructure
        services.AddScoped<IDoctorPresenceService, LegacyDoctorPresenceService>();

        // Admin infrastructure
        services.AddScoped<LegacyAdminAuthRepository>();
        services.AddScoped<LegacyDispatcherRepository>();

        return services;
    }
}
