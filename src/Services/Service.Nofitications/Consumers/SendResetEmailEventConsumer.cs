using EventBus.Events;
using MassTransit;
using MediatR;
using Service.Nofitications.Commands;

namespace Service.Nofitications.Consumers
{
    public class SendResetEmailEventConsumer : IConsumer<SendTokenVerifyEvent>
    {
        private IMediator _mediator;

        public SendResetEmailEventConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<SendTokenVerifyEvent> context)
        {
            var message = context.Message;
            await _mediator.Publish(new SendResetEmailCommand
            {
                Mail = message
            });

        }
    }
}
