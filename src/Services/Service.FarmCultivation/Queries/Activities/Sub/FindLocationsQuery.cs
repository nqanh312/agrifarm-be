using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs;
using SharedApplication.Pagination;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities.Sub
{
    public class FindLocationsQuery: IRequest<PagedList<LandVM>>
    {
        public string Key { get; set; }
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
    }

    public class FindLocationsQueryHandler : IRequestHandler<FindLocationsQuery, PagedList<LandVM>>
    {
        private ISQLRepository<CultivationContext, BaseComponent> _components;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<FindLocationsQueryHandler> _logger;

        public FindLocationsQueryHandler(ISQLRepository<CultivationContext, BaseComponent> components,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<FindLocationsQueryHandler> logger)
        {
            _components = components;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }
        public async Task<PagedList<LandVM>> Handle(FindLocationsQuery request, CancellationToken cancellationToken)
        {
            var rs  = await _components.GetMany(e=>e is FarmSoil && e.Name.ToLower()
                                            .Contains(request.Key.ToLower()) && e.SiteId == request.SiteId);
            
            return PagedList<LandVM>.ToPagedList(
                _mapper.Map<List<LandVM>>(rs),
                request.Pagination.PageNumber,
                request.Pagination.PageSize
            );
        }
    }
}
