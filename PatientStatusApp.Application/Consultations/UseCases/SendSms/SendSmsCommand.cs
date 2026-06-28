namespace PatientStatusApp.Application.Consultations.UseCases.SendSms;

public sealed record SendSmsCommand(
    string MobileNumber,
    string Language,
    string Message);
