using AutoMapper;
using EventBus.Events.Messages;
using Infrastructure.Common.Replication.Commands;
using MassTransit;
using MediatR;
using SharedDomain.Entities.FarmComponents;

namespace Service.FarmCultivation.Consumers.Replication
{
    public class EquipmentReplicatedConsumer : IConsumer<IntegrationEvent<FarmEquipment>>
    {
        private IMapper _mapper;
        private IMediator _mediator;
        private ILogger<EquipmentReplicatedConsumer> _logger;

        public EquipmentReplicatedConsumer(IMapper mapper,
            IMediator mediator,
            ILogger<EquipmentReplicatedConsumer> logger)
        {
            _mapper = mapper;
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<IntegrationEvent<FarmEquipment>> context)
        {
            var detail = context.Message.Data;

            //Console.WriteLine("Schedule...");

            await _mediator.Send(new SaveComponentCommand<FarmEquipment>
            {
                Item = detail,
                State = context.Message.State
            });
        }
    }
}
