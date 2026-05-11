using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Subscriptions;
using SharedApplication.Pagination;
using SharedDomain.Entities.Subscribe;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Queries.Subscriptions
{
    public class GetCurrentSubscriptionQuery : IRequest<SubscriptionResponse>   
    {
        public Guid SiteId { get; set; }
    }

    public class GetCurrentSubscriptionQueryHandler : IRequestHandler<GetCurrentSubscriptionQuery, SubscriptionResponse>
    {
        private readonly ISQLRepository<SiteContext, Subscripton> _repo;
        private readonly IMapper _mapper;

        public GetCurrentSubscriptionQueryHandler(ISQLRepository<SiteContext, Subscripton> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<SubscriptionResponse> Handle(GetCurrentSubscriptionQuery request, CancellationToken cancellationToken)
        {
            var rs = await _repo.GetOne(e => e.SiteId == request.SiteId && e.StartIn<= DateTime.Now && e.EndIn <= DateTime.Now);

            if(rs != null)
            {
                throw new NotFoundException();
            }

            return _mapper.Map<SubscriptionResponse>(rs);
        }
    }
}
