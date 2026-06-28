namespace PatientStatusApp.Infrastructure.Options;

public sealed class LegacyStoredProceduresOptions
{
    public const string SectionName = "LegacyStoredProcedures";

    public string GetPendingConsultations { get; set; } = "PatientER_GetAllPendingPatientsByDoctor";
    public string GetPendingForDispatcher { get; set; } = "Usp_PatientER_RequestVC_GetPendingForDisputsher";
    public string GetConsultationByVcId { get; set; } = "PatientER_GetRequestInformationByVCID";
    public string InsertCallStatusLog { get; set; } = "PatientER_InsertCallStatusLog";
    public string SaveSessionStatus { get; set; } = "PatientER_CreateSessionStatus";
    public string SaveSessionToken { get; set; } = "PatientER_UpdateSessionToken";
    public string TrackSession { get; set; } = "PatientER_TrackSession";
    public string GetSessionStatus { get; set; } = "PatientER_GetSessionStatus";

    // New for refactor:
    public string UpdateDoctorLogin { get; set; } = "sp_Doctor_UpdateLoginStatus";
    public string InsertDoctorActivity { get; set; } = "sp_Doctor_InsertActivityLog";
    public string UpdateClinicTime { get; set; } = "sp_Clinic_UpdateTime";
    public string UpdateInsurance { get; set; } = "sp_Insurance_Update";

    // Admin authentication (same SP the WCF DoctorSVC called)
    public string AdminSelectAdmin { get; set; } = "PatientER_SelectAdmin";

    // Dispatcher reschedule queue
    public string GetDispatcherReschedule { get; set; } = "PatientER_GetPatientRequestVC";

    // Dispatcher: update call status
    public string UpdateCallStatus { get; set; } = "PatientER_UpdateCallStatus";

    // Doctor notification center
    public string SendNotificationToAllDoctors { get; set; } = "usp_SendNotificationToAllDoctors";
    public string SendNotificationToSpecificDoctors { get; set; } = "usp_SendNotificationToSpecificDoctors";
    public string GetAllNotifications { get; set; } = "usp_GetAllNotifications";
    public string GetDoctorNotifications { get; set; } = "usp_GetDoctorNotifications";
    public string GetUnreadNotificationCount { get; set; } = "usp_GetUnreadNotificationCount";
    public string MarkNotificationRead { get; set; } = "usp_MarkNotificationRead";
    public string MarkAllNotificationsRead { get; set; } = "usp_MarkAllNotificationsRead";
}
