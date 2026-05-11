using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.Commands.Products;
using Service.FarmCultivation.DTOs.Productions;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Productions
{
    public class CreateProductionCommand : IRequest<ProductionFullResponse>
    {
        public Guid SiteId { get; set; }
        public Guid SeasonId { get; set; }
        public ProductionRequest Production { get; set; }
    }

    public class CreateProductionCommandHandler : IRequestHandler<CreateProductionCommand, ProductionFullResponse>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _productions;
        private ISQLRepository<CultivationContext, FarmProduct> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateProductionCommandHandler> _logger;
        private IMediator _mediator;

        public CreateProductionCommandHandler(ISQLRepository<CultivationContext, ProductionDetail> productions,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateProductionCommandHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons,
            ISQLRepository<CultivationContext, FarmProduct> products,
            IMediator mediator)
        {
            _productions = productions;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
            _products = products;
            _mediator = mediator;
        }

        public async Task<ProductionFullResponse> Handle(CreateProductionCommand request, CancellationToken cancellationToken)
        {
            /*
            TODO:
                - check valid time
            */

            var product = await _products.GetOne(e => e.FromSeedId == request.Production.Seed.Id);
            var proId = product?.Id ?? Guid.Empty;
            if (product == null)
            {
                proId = await _mediator.Send(new CreateProductProfileCommand
                {
                    SeedName =request.Production.Seed.Name,
                    SeedId = request.Production.Seed.Id,
                });
            }

            var item = new ProductionDetail
            {
                SeasonId = request.SeasonId,
                SiteId = request.SiteId,
                ProductId = proId,
                SeedId = request.Production.Seed.Id,
                LandId = request.Production.Land.Id,
            };

            await _productions.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ProductionFullResponse>(item);

        }
    }
}
