namespace PatientStatusApp.Domain.Consultations.Events;

public sealed record ConsultationTransferred(
    int VcId,
    string TransferredBy,
    int? TargetServiceId,
    bool IsToAdmin,
    string? Notes,
    DateTime OccurredOn) : Common.IDomainEvent;
