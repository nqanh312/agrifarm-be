using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Productions;
using Service.FarmCultivation.DTOs.Seasons;
using SharedApplication.Pagination;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Productions
{
    public class GetAllProductionsQuery : IRequest<CultivationResponse>
    {
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }

    public class GetAllProductionsQueryHandler : IRequestHandler<GetAllProductionsQuery, CultivationResponse>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetAllProductionsQueryHandler> _logger;

        public GetAllProductionsQueryHandler(ISQLRepository<CultivationContext, ProductionDetail> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetAllProductionsQueryHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<CultivationResponse> Handle(GetAllProductionsQuery request, CancellationToken cancellationToken)
        {

            var season = _seasons.GetMany(e => e.SiteId == request.SiteId).Result
                ?.OrderByDescending(e=>e.StartIn)
                .ToList();

            if (season == null || season.Count()==0)
            {
                throw new NotFoundException();
            }
            var curSeason = season.FirstOrDefault(e => e.StartIn <= DateTime.Now && e.EndIn >= DateTime.Now);

            var items = _products.GetMany(e => e.SiteId == request.SiteId,
                                                ls => ls.Include(x => x.Season)
                                                    .Include(x => x.Land)
                                                    .Include(x => x.Seed)
                                                    .Include(x => x.Product)
                                                    )
                .Result
                ?.OrderByDescending(e => e.Season.StartIn)
                .ToList(); ;

            if(request.Start!=null && request.End!=null)
            {

                items = items.Where(e=>e.Season.StartIn>=request.Start && e.Season.EndIn<=request.End).ToList();
            }

            return new()
            {
                Season = _mapper.Map<SeasonResponse>(curSeason),
                Productions = PagedList<ProductionResponse>.ToPagedList(
                    _mapper.Map<List<ProductionResponse>>(items),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                )
            };
                
                
        }
    }



}
