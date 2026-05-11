using EventBus.Events;
using MediatR;
using Service.Nofitications.Services;

namespace Service.Nofitications.Commands
{
    public class SendResetEmailCommand : INotification
    {
        public SendTokenVerifyEvent Mail { get; set; }

    }

    public class SendResetEmailCommandHandler : INotificationHandler<SendResetEmailCommand>
    {
        private readonly IMailService _mailService;

        public SendResetEmailCommandHandler(IMailService mailService)
        {
            _mailService = mailService;
        }

        public async Task Handle(SendResetEmailCommand notification, CancellationToken cancellationToken)
        {
            await _mailService.SendVerifyTokenEmailAsync(notification.Mail);
        }
    }
}
