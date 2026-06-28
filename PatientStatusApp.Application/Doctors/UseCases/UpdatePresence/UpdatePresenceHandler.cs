using PatientStatusApp.Application.Doctors.Contracts;

namespace PatientStatusApp.Application.Doctors.UseCases.UpdatePresence;

public sealed class UpdatePresenceHandler(IDoctorPresenceService presenceService)
{
    public async Task<bool> HandleAsync(UpdatePresenceCommand command, CancellationToken cancellationToken)
    {
        var updateResult = await presenceService.UpdateStatusAsync(
            command.UserId, command.DoctorId, command.ProjectId, command.Status, cancellationToken);

        if (!updateResult.IsSuccess)
        {
            return false;
        }

        await presenceService.LogActivityAsync(command.DoctorId, command.ProjectId, command.Status, cancellationToken);
        return true;
    }
}
