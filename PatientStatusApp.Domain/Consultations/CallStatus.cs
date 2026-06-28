namespace PatientStatusApp.Domain.Consultations;

public enum CallStatus : short
{
    Pending = 1,
    AcceptByDoctor = 2,
    OnCall = 3,
    CompletedWithCharge = 4,
    EndByDoctor = 5,
    EndByPatient = 6,
    NoAnswer = 7,
    CancelByPatient = 8,
    TransferToDispatcher = 13,
    RequestDeleted = 20
}
