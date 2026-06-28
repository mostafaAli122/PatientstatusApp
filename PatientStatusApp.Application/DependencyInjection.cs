using Microsoft.Extensions.DependencyInjection;
using PatientStatusApp.Application.Consultations.UseCases.AcceptConsultation;
using PatientStatusApp.Application.Consultations.UseCases.CompleteConsultation;
using PatientStatusApp.Application.Consultations.UseCases.GetConsultation;
using PatientStatusApp.Application.Consultations.UseCases.GetPendingConsultations;
using PatientStatusApp.Application.Consultations.UseCases.SendSms;
using PatientStatusApp.Application.Consultations.UseCases.TrackSession;
using PatientStatusApp.Application.Consultations.UseCases.TransferConsultation;
using PatientStatusApp.Application.Consultations.UseCases.TransferToAdmin;
using PatientStatusApp.Application.Doctors.UseCases.UpdatePresence;
using PatientStatusApp.Application.Notifications.UseCases.GetAdminNotifications;
using PatientStatusApp.Application.Notifications.UseCases.GetActiveDoctors;
using PatientStatusApp.Application.Notifications.UseCases.GetDoctorNotifications;
using PatientStatusApp.Application.Notifications.UseCases.GetNotificationReadReceipts;
using PatientStatusApp.Application.Notifications.UseCases.GetUnreadCount;
using PatientStatusApp.Application.Notifications.UseCases.MarkAllNotificationsRead;
using PatientStatusApp.Application.Notifications.UseCases.MarkNotificationRead;
using PatientStatusApp.Application.Notifications.UseCases.SendNotification;

namespace PatientStatusApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Consultation use cases
        services.AddScoped<GetPendingConsultationsHandler>();
        services.AddScoped<GetConsultationHandler>();
        services.AddScoped<AcceptConsultationHandler>();
        services.AddScoped<CompleteConsultationHandler>();
        services.AddScoped<TransferToAdminHandler>();
        services.AddScoped<TransferConsultationHandler>();
        services.AddScoped<TrackSessionHandler>();
        services.AddScoped<SendSmsHandler>();

        // Doctor use cases
        services.AddScoped<UpdatePresenceHandler>();

        // Notification use cases
        services.AddScoped<SendNotificationHandler>();
        services.AddScoped<GetAdminNotificationsHandler>();
        services.AddScoped<GetActiveDoctorsHandler>();
        services.AddScoped<GetDoctorNotificationsHandler>();
        services.AddScoped<GetNotificationReadReceiptsHandler>();
        services.AddScoped<GetUnreadCountHandler>();
        services.AddScoped<MarkNotificationReadHandler>();
        services.AddScoped<MarkAllNotificationsReadHandler>();

        return services;
    }
}
