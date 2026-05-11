using EventBus.Defaults;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Services.Nofitications.Hubs;

namespace Service.Nofitications.Commands
{
    public class WarningDiseaseCommand : INotification
    {

        public string Target { get; set; }
        public string Message { get; set; }
        public NotifyType Type { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Reference { get; set; } = null;

    }

    public class WarningDiseaseCommandHandler : INotificationHandler<WarningDiseaseCommand>
    {
        private readonly IHubContext<NotifyHub> _hub;

        public WarningDiseaseCommandHandler(IHubContext<NotifyHub> hub)
        {
            _hub = hub;
        }

        public async Task Handle(WarningDiseaseCommand notification, CancellationToken cancellationToken)
        {
            

            //await Task.Delay(1000);


            await _hub.Clients
                .Group(notification.Target)
                .SendAsync("Noti", notification.Type, notification.Message, notification.CreatedDate, notification.Reference);


            
        }
    }
}
