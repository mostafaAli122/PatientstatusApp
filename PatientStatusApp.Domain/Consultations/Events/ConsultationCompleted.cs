namespace PatientStatusApp.Domain.Consultations.Events;

public sealed record ConsultationCompleted(
    int VcId,
    string AcceptedBy,
    int ProjectId,
    bool WasCharged,
    DateTime OccurredOn) : Common.IDomainEvent;
