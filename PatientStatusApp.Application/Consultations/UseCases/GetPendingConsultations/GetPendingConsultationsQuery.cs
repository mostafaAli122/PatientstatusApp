namespace PatientStatusApp.Application.Consultations.UseCases.GetPendingConsultations;

public sealed record GetPendingConsultationsQuery(string DoctorUserId, int ProjectId, int SourceId);
