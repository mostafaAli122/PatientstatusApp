namespace PatientStatusApp.Application.Consultations.UseCases.AcceptConsultation;

public sealed record AcceptConsultationCommand(
    int VcId,
    string DoctorUserId,
    int DoctorId,
    string DoctorName,
    int ProjectId,
    string ProjectName,
    int SourceId,
    bool IsRecall,
    int? CreatedBy);
