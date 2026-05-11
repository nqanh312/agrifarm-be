using EventBus.Defaults;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Services.Nofitications.Hubs;

namespace Service.Nofitications.Commands
{
    public class MakeNotifyCommand: INotification
    {

        public string Target { get; set; }
        public string Message { get; set; }
        public NotifyType Type { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Reference { get; set; } = null;

    }

    public class MakeNotifyCommandHandler : INotificationHandler<MakeNotifyCommand>
    {
        private readonly IHubContext<NotifyHub> _hub;

        public MakeNotifyCommandHandler(IHubContext<NotifyHub> hub)
        {
            _hub = hub;
        }

        public async Task Handle(MakeNotifyCommand notification, CancellationToken cancellationToken)
        {
            

            //await Task.Delay(1000);


            await _hub.Clients
                .Group(notification.Target)
                .SendAsync("Noti", notification.Type, notification.Message, notification.CreatedDate, notification.Reference);


            
        }
    }
}
