using PatientStatusApp.Domain.Common;

namespace PatientStatusApp.Application.Consultations.Contracts;

public interface ISmsService
{
    Task<Result> SendAsync(string mobileNumber, string language, string message, CancellationToken cancellationToken);
}
