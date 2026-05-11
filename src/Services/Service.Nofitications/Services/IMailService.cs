using AutoMapper.Internal;
using EventBus.Events;
using Service.Nofitications.Utils.Mail;

namespace Service.Nofitications.Services
{
    public interface IMailService
    {
        Task SendEmailAsync(MailRequest mailRequest);
        Task SendWelcomeEmailAsync(WelcomeEvent request);
        Task SendVerifyTokenEmailAsync(SendTokenVerifyEvent request);
    }
}
