using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Productions;
using SharedApplication.Pagination;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs;

namespace Service.FarmCultivation.Queries.Productions
{
    public class GetProductionsByProductQuery : IRequest<PagedList<ProductionResponse>>
    {
        public Guid ProductId { get; set; }
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
    }

    public class GetProductionsByProductQueryHandler : IRequestHandler<GetProductionsByProductQuery, PagedList<ProductionResponse>>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetProductionsByProductQueryHandler> _logger;

        public GetProductionsByProductQueryHandler(ISQLRepository<CultivationContext, ProductionDetail> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetProductionsByProductQueryHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<PagedList<ProductionResponse>> Handle(GetProductionsByProductQuery request, CancellationToken cancellationToken)
        {


            var items = await _products.GetMany(e => e.ProductId == request.ProductId,
                                                ls => ls.Include(x => x.Season)
                                                    .Include(x => x.Land)
                                                    .Include(x => x.Product)
                                                    .Include(x => x.Seed));

            var rs = items.Select(e =>
            {
                var item = _mapper.Map<ProductionResponse>(e);
                item.SeedRef = _mapper.Map<SeedVM>(e.Seed);
                return item;
            });

            return PagedList<ProductionResponse>.ToPagedList(
                    rs,
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }
}
