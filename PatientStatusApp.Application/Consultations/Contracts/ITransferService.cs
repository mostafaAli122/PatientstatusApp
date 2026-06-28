using PatientStatusApp.Domain.Common;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface ITransferService
{
    Task<Result> TransferToAdminAsync(
        int vcId,
        string actorUserId,
        int projectId,
        string? notes,
        CancellationToken cancellationToken);

    /// <summary>
    /// Transfer patient to another clinic/service. Verifies fees before allowing the transfer.
    /// </summary>
    Task<Result> TransferToServiceAsync(
        int vcId,
        int targetServiceId,
        int originClinicId,
        string actorDoctorId,
        int projectId,
        string? notes,
        CancellationToken cancellationToken);
}
