using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Experts;
using SharedApplication.Pagination;
using SharedDomain.Entities.Training;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Experts
{
    public class GetExpertsQuery : IRequest<PagedList<FullExpertResponse>>
    {
        public PaginationRequest Pagination { get; set; } = new();
        public Guid SiteId { get; set; }
        public string Key { get; set; }
    }

    public class GetExpertsQueryHandler : IRequestHandler<GetExpertsQuery, PagedList<FullExpertResponse>>
    {

        private ISQLRepository<CultivationContext, ExpertInfo> _experts;
        private IUnitOfWork<CultivationContext> _unit;
        private IMapper _mapper;
        private ILogger<GetExpertsQueryHandler> _logger;

        public GetExpertsQueryHandler(ISQLRepository<CultivationContext, ExpertInfo> experts,
            IMapper mapper,
            ILogger<GetExpertsQueryHandler> logger,
            IUnitOfWork<CultivationContext> unit)
        {
            _experts = experts;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<PagedList<FullExpertResponse>> Handle(GetExpertsQuery request, CancellationToken cancellationToken)
        {
            var items = await _experts.GetMany(e => e.SiteId == request.SiteId && e.FullName.ToLower().Contains(request.Key));
            items = items.OrderBy(e=>e.FullName).ToList();



            return PagedList<FullExpertResponse>.ToPagedList(
                    _mapper.Map<List<FullExpertResponse>>(items),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }
}
