namespace PatientStatusApp.Domain.Consultations.Events;

public sealed record ConsultationAccepted(
    int VcId,
    string DoctorUserId,
    int ProjectId,
    DateTime OccurredOn) : Common.IDomainEvent;
