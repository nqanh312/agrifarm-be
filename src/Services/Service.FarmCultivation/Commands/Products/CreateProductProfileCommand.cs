using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.Commands.Productions;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;
using SharedDomain.Entities.FarmComponents;

namespace Service.FarmCultivation.Commands.Products
{
    public class CreateProductProfileCommand: IRequest<Guid>
    {
        public Guid SeedId { get; set; }
        public string SeedName { get; set; }
    }

    public class CreateProductProfileCommandHandler : IRequestHandler<CreateProductProfileCommand, Guid>
    {

        private ISQLRepository<CultivationContext, FarmProduct> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateProductProfileCommandHandler> _logger;

        public CreateProductProfileCommandHandler(ISQLRepository<CultivationContext, FarmProduct> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateProductProfileCommandHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }
        public async Task<Guid> Handle(CreateProductProfileCommand request, CancellationToken cancellationToken)
        {
            var item = new FarmProduct
            {
                FromSeedId = request.SeedId,
                Name = request.SeedName
            };

            await _products.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);


            return Guid.Empty;
        }
    }
}
