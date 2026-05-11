using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Productions;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Productions
{
    public class GetProductionByIdQuery : IRequest<ProductionFullResponse>
    {
        public Guid Id { get; set; }
    }

    public class GetProductionByIdQueryHandler : IRequestHandler<GetProductionByIdQuery, ProductionFullResponse>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetProductionByIdQueryHandler> _logger;

        public GetProductionByIdQueryHandler(ISQLRepository<CultivationContext, ProductionDetail> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetProductionByIdQueryHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<ProductionFullResponse> Handle(GetProductionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _products.GetOne(e => e.Id == request.Id,
                                        ls => ls.Include(x => x.Season)
                                              .Include(x => x.Land)
                                              .Include(x => x.Seed));

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            return _mapper.Map<ProductionFullResponse>(item);

        }
    }
}
