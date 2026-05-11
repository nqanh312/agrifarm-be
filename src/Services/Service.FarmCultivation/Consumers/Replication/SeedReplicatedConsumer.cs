using AutoMapper;
using EventBus.Events.Messages;
using Infrastructure.Common.Replication.Commands;
using MassTransit;
using MediatR;
using SharedDomain.Entities.FarmComponents;

namespace Service.FarmCultivation.Consumers.Replication
{
    public class SeedReplicatedConsumer : IConsumer<IntegrationEvent<FarmSeed>>
    {
        private IMapper _mapper;
        private IMediator _mediator;
        private ILogger<SeedReplicatedConsumer> _logger;

        public SeedReplicatedConsumer(IMapper mapper,
            IMediator mediator,
            ILogger<SeedReplicatedConsumer> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IntegrationEvent<FarmSeed>> context)
        {
            var detail = context.Message.Data;


            await _mediator.Send(new SaveComponentCommand<FarmSeed>
            {
                Item = detail,
                State = context.Message.State
            });
        }
    }
}
