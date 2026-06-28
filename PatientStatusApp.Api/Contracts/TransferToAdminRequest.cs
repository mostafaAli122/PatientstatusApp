namespace PatientStatusApp.Api.Contracts;

public sealed record TransferToAdminRequest(string ActorUserId, int ProjectId, string? Notes);
