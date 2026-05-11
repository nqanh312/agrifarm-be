using AutoMapper;
using EventBus.Defaults;
using EventBus.Utils;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using Service.FarmCultivation.Commands.Productions;
using Service.FarmCultivation.DTOs.Seasons;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;


namespace Service.FarmCultivation.Queries.Seasons
{
    public class CreateSeasonCommand : IRequest<SeasonDetailResponse>
    {
        public SeasonCreateRequest Season { get; set; }
        public Guid SiteId { get; set; }
    }

    public class CreateSeasonCommandHandler : IRequestHandler<CreateSeasonCommand, SeasonDetailResponse>
    {
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateSeasonCommandHandler> _logger;
        private IPublishEndpoint _bus;
        private IMediator _mediator;

        public CreateSeasonCommandHandler(ISQLRepository<CultivationContext, CultivationSeason> seasons,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateSeasonCommandHandler> logger,
            IPublishEndpoint bus,
            IMediator mediator)
        {
            _seasons = seasons;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _bus = bus;
            _mediator = mediator;
        }

        public async Task<SeasonDetailResponse> Handle(CreateSeasonCommand request, CancellationToken cancellationToken)
        {

            var item = _mapper.Map<CultivationSeason>(request.Season);
            item.SiteId = request.SiteId;
            
            await _seasons.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);

            if (request.Season.ProductionDetails.Any())
            {
                foreach (var p in request.Season.ProductionDetails)
                {
                    await _mediator.Send(new CreateProductionCommand
                    {
                        Production = new()
                        {
                            Land = p.Land,
                            Seed = p.Seed,

                        },
                        SeasonId = item.Id,
                        SiteId = request.SiteId,
                    });
                }
            }
            //await _bus.ReplicateSeason(item, EventState.Add);

            return _mapper.Map<SeasonDetailResponse>(item);
        }
    }
}
