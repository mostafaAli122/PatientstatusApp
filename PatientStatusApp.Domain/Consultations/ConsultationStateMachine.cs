namespace PatientStatusApp.Domain.Consultations;

/// <summary>
/// Domain service that encodes all legal call-status transitions.
/// Replaces the scattered integer checks spread across PatientController.
/// </summary>
public static class ConsultationStateMachine
{
    private static readonly IReadOnlyDictionary<CallStatus, IReadOnlySet<CallStatus>> _allowedTransitions =
        new Dictionary<CallStatus, IReadOnlySet<CallStatus>>
        {
            [CallStatus.Pending] = new HashSet<CallStatus>
            {
                CallStatus.AcceptByDoctor,
                CallStatus.RequestDeleted,
                CallStatus.TransferToDispatcher
            },
            [CallStatus.AcceptByDoctor] = new HashSet<CallStatus>
            {
                CallStatus.OnCall,
                CallStatus.Pending,             // patient offline → revert
                CallStatus.TransferToDispatcher,
                CallStatus.RequestDeleted
            },
            [CallStatus.OnCall] = new HashSet<CallStatus>
            {
                CallStatus.CompletedWithCharge,
                CallStatus.EndByDoctor,
                CallStatus.EndByPatient,
                CallStatus.NoAnswer,
                CallStatus.CancelByPatient,
                CallStatus.TransferToDispatcher
            },
            [CallStatus.TransferToDispatcher] = new HashSet<CallStatus>
            {
                CallStatus.RequestDeleted
            },
            // Terminal states — no further transitions allowed.
            [CallStatus.CompletedWithCharge] = new HashSet<CallStatus>(),
            [CallStatus.EndByDoctor]         = new HashSet<CallStatus>(),
            [CallStatus.EndByPatient]        = new HashSet<CallStatus>(),
            [CallStatus.NoAnswer]            = new HashSet<CallStatus>(),
            [CallStatus.CancelByPatient]     = new HashSet<CallStatus>(),
            [CallStatus.RequestDeleted]      = new HashSet<CallStatus>()
        };

    public static bool CanTransition(CallStatus current, CallStatus next) =>
        _allowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);

    public static bool IsTerminal(CallStatus status) =>
        _allowedTransitions.TryGetValue(status, out var allowed) && allowed.Count == 0;

    public static Common.Result Validate(CallStatus current, CallStatus next)
    {
        if (!CanTransition(current, next))
        {
            return Common.Result.Failure(
                $"Cannot transition from '{current}' to '{next}'.");
        }
        return Common.Result.Success();
    }
}
