namespace PatientStatusApp.Application.Consultations.UseCases.AcceptConsultation;

public sealed record AcceptConsultationResult(bool IsSuccess, string Message, string? SessionId, string? DoctorToken, string? PatientToken);
