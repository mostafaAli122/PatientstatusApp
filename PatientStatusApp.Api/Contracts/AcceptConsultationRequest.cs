namespace PatientStatusApp.Api.Contracts;

public sealed record AcceptConsultationRequest(
    string DoctorUserId,
    int DoctorId,
    string DoctorName,
    int ProjectId,
    string ProjectName,
    int SourceId,
    bool IsRecall,
    int? CreatedBy);
