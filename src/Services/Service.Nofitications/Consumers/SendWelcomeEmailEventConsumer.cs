using EventBus.Events;
using MassTransit;
using MediatR;
using Service.Nofitications.Commands;

namespace Service.Nofitications.Consumers
{
    public class SendWelcomeEmailEventConsumer : IConsumer<WelcomeEvent>
    {
        private IMediator _mediator;

        public SendWelcomeEmailEventConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<WelcomeEvent> context)
        {
            var message = context.Message;
            await _mediator.Publish(new SendWelcomeEmailCommand
            {
                Mail = message
            });

        }
    }
}
