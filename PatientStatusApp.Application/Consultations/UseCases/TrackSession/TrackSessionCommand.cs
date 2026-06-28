namespace PatientStatusApp.Application.Consultations.UseCases.TrackSession;

public sealed record TrackSessionCommand(int VcId, string SessionId, bool IsEnd);
