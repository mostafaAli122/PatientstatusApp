using PatientStatusApp.Application.Consultations.Contracts;

namespace PatientStatusApp.Application.Consultations.UseCases.SendSms;

public sealed class SendSmsHandler(ISmsService smsService)
{
    private const string ArabicTemplate =
        "عزيزي المراجع, يحاول الطبيب التواصل معك الان, الرجاء التاكد من اتباع الخطوات التالية:\n" +
        " - تسجيل الدخول على تطبيق مجموعة الحبيب الطبية\n" +
        " - التاكد من ان شاشة الجوال مفتوحة\n" +
        " - التاكد من ان التطبيق مفتوح على الصفحه الرئيسية";

    private const string EnglishTemplate =
        "Dear Customer, the doctor is trying to communicate with you now, please:\n" +
        " - Log in on the Al Habib Medical Group application\n" +
        " - Make sure that the mobile screen is unlocked\n" +
        " - Make sure the application is open on the home page";

    public async Task<bool> HandleAsync(SendSmsCommand command, CancellationToken cancellationToken)
    {
        var message = string.IsNullOrWhiteSpace(command.Message)
            ? (command.Language.Equals("ar", StringComparison.OrdinalIgnoreCase) ? ArabicTemplate : EnglishTemplate)
            : command.Message;

        var result = await smsService.SendAsync(command.MobileNumber, command.Language, message, cancellationToken);
        return result.IsSuccess;
    }
}
