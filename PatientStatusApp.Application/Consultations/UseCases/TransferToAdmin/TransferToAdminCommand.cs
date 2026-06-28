namespace PatientStatusApp.Application.Consultations.UseCases.TransferToAdmin;

public sealed record TransferToAdminCommand(
    int VcId,
    string ActorUserId,
    int ProjectId,
    string? Notes);
