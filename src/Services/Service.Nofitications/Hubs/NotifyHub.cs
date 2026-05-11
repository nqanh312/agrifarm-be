using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Services.Nofitications.Hubs
{
    //[Authorize]
    public class NotifyHub : Hub
    {
        public NotifyHub()
        {
            
        }

        public override Task OnConnectedAsync()
        {
            

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

        public Task JoinGroup(string groupName)
        {
            Console.WriteLine("Join: " + groupName??"null");
            return Groups.AddToGroupAsync(Context.ConnectionId, groupName??"common");
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }
}
