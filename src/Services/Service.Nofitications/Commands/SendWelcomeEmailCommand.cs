using EventBus.Events;
using MediatR;
using Service.Nofitications.Services;
using Service.Nofitications.Utils.Mail;

namespace Service.Nofitications.Commands
{
    public class SendWelcomeEmailCommand : INotification
    {
        public WelcomeEvent Mail { get; set; }

    }

    public class SendWelcomeEmailCommandHandler : INotificationHandler<SendWelcomeEmailCommand>
    {
        private readonly IMailService _mailService;

        public SendWelcomeEmailCommandHandler(IMailService mailService)
        {
            _mailService = mailService;
        }

        public async Task Handle(SendWelcomeEmailCommand notification, CancellationToken cancellationToken)
        {
            await _mailService.SendWelcomeEmailAsync(notification.Mail);
        }
    }
}
