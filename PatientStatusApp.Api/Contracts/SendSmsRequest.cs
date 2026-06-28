namespace PatientStatusApp.Api.Contracts;

public sealed record SendSmsRequest(string MobileNumber, string Language, string? Message);
