using AutoMapper;
using EventBus.Events.Messages;
using Infrastructure.Common.Replication.Commands;
using MassTransit;
using MediatR;
using SharedDomain.Entities.FarmComponents;

namespace Service.FarmCultivation.Consumers.Replication
{
    public class LandReplicatedConsumer : IConsumer<IntegrationEvent<FarmSoil>>
    {
        private IMapper _mapper;
        private IMediator _mediator;
        private ILogger<LandReplicatedConsumer> _logger;

        public LandReplicatedConsumer(IMapper mapper,
            IMediator mediator,
            ILogger<LandReplicatedConsumer> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IntegrationEvent<FarmSoil>> context)
        {
            var detail = context.Message.Data;


            await _mediator.Send(new SaveComponentCommand<FarmSoil>
            {
                Item = detail,
                State = context.Message.State
            });
        }
    }
}
