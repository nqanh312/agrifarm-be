using MediatR;
using Service.Nofitications.Services;
using Service.Nofitications.Utils.Mail;

namespace Service.Nofitications.Commands
{
    public class SendMailCommand: INotification
    {
        public MailRequest Mail {  get; set; }

    }

    public class SendMailCommandHandler : INotificationHandler<SendMailCommand>
    {
        private readonly IMailService _mailService;

        public SendMailCommandHandler(IMailService mailService)
        {
            _mailService = mailService;
        }

        public async Task Handle(SendMailCommand notification, CancellationToken cancellationToken)
        {
            await _mailService.SendEmailAsync(notification.Mail);
        }
    }
}
