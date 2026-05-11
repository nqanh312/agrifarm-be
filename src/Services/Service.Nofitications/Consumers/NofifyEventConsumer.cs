using EventBus.Defaults;
using EventBus.Events;
using MassTransit;
using MediatR;
using Service.Nofitications.Commands;

namespace Service.Nofitications.Consumers
{
    public class NofifyEventConsumer : IConsumer<NotifyEvent>
    {
        private IMediator _mediator;

        public NofifyEventConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<NotifyEvent> context)
        {
            var message = context.Message;

            foreach (var e in message.TargetIds)
            {
                await _mediator.Publish(new MakeNotifyCommand
                {
                    Type = message.Type,
                    Target = e,
                    CreatedDate = message.CreatedDate,
                    Message = message.Content,
                    Reference = message.ReferenceTo
                });
            }

        }
    }
}
