using AutoMapper;
using EventBus.Defaults;
using EventBus.Utils;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Seasons
{
    public class DeleteSeasonCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
    }

    public class DeleteSeasonCommandHandler : IRequestHandler<DeleteSeasonCommand, Guid>
    {
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<DeleteSeasonCommandHandler> _logger;
        private IPublishEndpoint _bus;

        public DeleteSeasonCommandHandler(ISQLRepository<CultivationContext, CultivationSeason> seasons,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<DeleteSeasonCommandHandler> logger,
            IPublishEndpoint bus)
        {
            _seasons = seasons;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _bus = bus;
        }

        public async Task<Guid> Handle(DeleteSeasonCommand request, CancellationToken cancellationToken)
        {
            var item = await _seasons.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            await _seasons.SoftDeleteAsync(item);
            await _unit.SaveChangesAsync();

            await _bus.ReplicateSeason(item, EventState.SoftDelete);

            return item.Id;

        }
    }
}
