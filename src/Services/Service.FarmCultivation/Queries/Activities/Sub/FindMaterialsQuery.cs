using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs;
using SharedApplication.Pagination;
using SharedDomain.Defaults.Converters;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities.Sub
{
    public class FindMaterialsQuery: IRequest<PagedList<ComponentResponse>>
    {
        public string Cate {  get; set; }
        public string Key { get; set; }
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
    }

    public class FindMaterialsQueryHandler : IRequestHandler<FindMaterialsQuery, PagedList<ComponentResponse>>
    {
        private ISQLRepository<CultivationContext, BaseComponent> _components;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<FindMaterialsQueryHandler> _logger;

        public FindMaterialsQueryHandler(ISQLRepository<CultivationContext, BaseComponent> components,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<FindMaterialsQueryHandler> logger)
        {
            _components = components;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }
        public async Task<PagedList<ComponentResponse>> Handle(FindMaterialsQuery request, CancellationToken cancellationToken)
        {
            var catType = request.Cate.GetTypeFromCate();

            var rs  = await _components.GetMany(e=>
                                            e is FarmPesticide
                                            ||e is FarmPesticide
                                            ||e is FarmSeed
                                            ||e is FarmEquipment
                                            &&
                                            e.Name.ToLower()
                                            .Contains(request.Key.ToLower()) && e.SiteId == request.SiteId);

            if(catType != typeof(BaseComponent))
            {
                rs = rs.Where(e=> e.GetType() == catType).ToList();
            }
            rs = rs.OrderBy(e=> e.Name).ToList();

            return PagedList<ComponentResponse>.ToPagedList(
                _mapper.Map<List<ComponentResponse>>(rs),
                request.Pagination.PageNumber,
                request.Pagination.PageSize
            );
        }
    }
}
