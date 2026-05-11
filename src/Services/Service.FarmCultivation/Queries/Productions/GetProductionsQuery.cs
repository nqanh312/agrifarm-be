using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Productions;
using SharedApplication.Pagination;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Productions
{
    public class GetProductionsQuery : IRequest<PagedList<ProductionFullResponse>>
    {
        public Guid SeasonId { get; set; }
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
        public string Key { get; set; }
    }

    public class GetProductionsQueryHandler : IRequestHandler<GetProductionsQuery, PagedList<ProductionFullResponse>>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetProductionsQueryHandler> _logger;

        public GetProductionsQueryHandler(ISQLRepository<CultivationContext, ProductionDetail> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetProductionsQueryHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<PagedList<ProductionFullResponse>> Handle(GetProductionsQuery request, CancellationToken cancellationToken)
        {

            var season = await _seasons.GetOne(e => e.Id == request.SeasonId && e.SiteId == request.SiteId);
            if (season == null)
            {
                throw new NotFoundException();
            }

            var items = await _products.GetMany(e => e.SeasonId == request.SeasonId
                                                    && e.SiteId == request.SiteId,
                                                ls => ls.Include(x => x.Season)
                                                    .Include(x => x.Land)
                                                    .Include(x => x.Seed));


            return PagedList<ProductionFullResponse>.ToPagedList(
                    _mapper.Map<List<ProductionFullResponse>>(items),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }



}
