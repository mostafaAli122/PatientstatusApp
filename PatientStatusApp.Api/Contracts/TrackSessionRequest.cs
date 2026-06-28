namespace PatientStatusApp.Api.Contracts;

public sealed record TrackSessionRequest(string SessionId, bool IsEnd);
