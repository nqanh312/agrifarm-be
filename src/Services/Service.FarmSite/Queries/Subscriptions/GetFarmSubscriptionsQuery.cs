using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Farms;
using Service.FarmSite.DTOs.Subscriptions;
using SharedApplication.Pagination;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Subscribe;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Queries.Subscriptions
{
    public class GetFarmSubscriptionsQuery : IRequest<PagedList<SubscriptionResponse>>
    {
        public PaginationRequest Pagination { get; set; } = new();
        public Guid SiteId { get; set; }
    }

    public class GetFarmSubscriptionsQueryHandler : IRequestHandler<GetFarmSubscriptionsQuery, PagedList<SubscriptionResponse>>
    {
        private readonly ISQLRepository<SiteContext, Subscripton> _repo;
        private readonly IMapper _mapper;

        public GetFarmSubscriptionsQueryHandler(ISQLRepository<SiteContext, Subscripton> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public Task<PagedList<SubscriptionResponse>> Handle(GetFarmSubscriptionsQuery request, CancellationToken cancellationToken)
        {
            var rs = _repo.GetMany(e => e.SiteId == request.SiteId).Result!
                        .OrderByDescending(x => x.StartIn)
                        .ToList();



            return Task.FromResult(
                PagedList<SubscriptionResponse>.ToPagedList(
                    _mapper.Map<List<SubscriptionResponse>>(rs),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                ));
        }
    }
}
