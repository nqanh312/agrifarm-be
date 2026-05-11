using AutoMapper;
using EventBus.Events.Messages;
using Infrastructure.Common.Replication.Commands;
using MassTransit;
using MediatR;
using SharedDomain.Entities.Users;

namespace Service.FarmCultivation.Consumers.Replication
{
    public class UserReplicatedConsumer : IConsumer<IntegrationEvent<MinimalUserInfo>>
    {
        private IMapper _mapper;
        private IMediator _mediator;
        private ILogger<UserReplicatedConsumer> _logger;

        public UserReplicatedConsumer(IMapper mapper,
            IMediator mediator,
            ILogger<UserReplicatedConsumer> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IntegrationEvent<MinimalUserInfo>> context)
        {
            var detail = context.Message.Data;


            await _mediator.Send(new SaveEntityCommand<MinimalUserInfo>
            {
                Item = detail,
                State = context.Message.State
            });
        }
    }
}
