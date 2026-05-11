using EventBus.Defaults;
using EventBus.Events;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Utils
{
    public static class NotifyMessageExtensions
    {
        public static async Task<IBus> SendNotify(this IBus bus, NotifyEvent @event)
        {
            await bus.SendToEndpoint(@event, EventQueue.NotifyQueue);

            return bus;
        }

        public static async Task<IBus> SendWelcomeMail(this IBus bus, WelcomeEvent @event)
        {
            await bus.SendToEndpoint(@event, EventQueue.WelcomeMail);

            return bus;
        }

        public static async Task<IBus> SendVerifyToken(this IBus bus, SendTokenVerifyEvent @event)
        {
            await bus.SendToEndpoint(@event, EventQueue.VerifyToken);

            return bus;
        }
    }
}
