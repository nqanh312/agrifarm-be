using AutoMapper;
using Infrastructure.Identity.Contexts;
using MediatR;
using Service.Identity.DTOs.User;
using SharedApplication.Authorize.Contracts;
using SharedApplication.Times;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Users;
using SharedDomain.Repositories.Base;
using System.Security.Principal;

namespace Service.Identity.Queries
{
    public class StaticStaffQuery : IRequest<StaticStaffResponse>
    {
        public StaticStaffRequest Statistic { get; set; }
        public Guid SiteId { get; set; }
    }

    public class StaticStaffQueryHandler : IRequestHandler<StaticStaffQuery, StaticStaffResponse>
    {
        private IIdentityService _identity;
        private IUnitOfWork<IdentityContext> _unit;
        private IMapper _mapper;
        private ILogger<StaticStaffQueryHandler> _logger;

        

        public StaticStaffQueryHandler(IIdentityService identity,
            IUnitOfWork<IdentityContext> unit,
            ILogger<StaticStaffQueryHandler> logger,
            IMapper mapper)
        {
            _unit = unit;
            _identity = identity;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<StaticStaffResponse> Handle(StaticStaffQuery request, CancellationToken cancellationToken)
        {


            var items = _identity.GetMembersWithRoles(e =>
                            !e.IsDeleted
                            && e.CreatedDate > request.Statistic.Start
                            && e.CreatedDate < request.Statistic.End
                            && e.SiteId == request.SiteId
                            );

            var max = items.Max();
            var sum = items.Count();
            var prevRate = 0.0;
            var prevStart = DateTime.Today;
            var prevEnd = DateTime.Today;
            var range = request.Statistic.End.GetMonthRange(request.Statistic.Start);
            switch (request.Statistic.ViewBy)
            {
                case Period.Year:
                    prevStart = (request.Statistic.Start.AddYears(-1));
                    prevEnd = (request.Statistic.End.AddYears(-1));
                    break;
                case Period.Month:
                    prevStart = (request.Statistic.Start.AddMonths(-1));
                    prevEnd = (request.Statistic.End.AddMonths(-1));
                    break;
                case Period.PrevRange:
                    prevStart = (request.Statistic.Start.AddMonths(-range));
                    prevEnd = (request.Statistic.End.AddMonths(-range));
                    break;
            }

            var prevs = _identity.GetMembersWithRoles(e =>
                            !e.IsDeleted
                            && e.CreatedDate > prevStart
                            && e.CreatedDate < prevEnd
                            && e.SiteId == request.SiteId
                            );
            var prevSum = prevs.Count();


            var dif = (double)(sum - prevSum) / prevSum * 100;


            return new()
            {
                Sum = sum,
                DifferenceRate = dif
            };
        }
    }
}
