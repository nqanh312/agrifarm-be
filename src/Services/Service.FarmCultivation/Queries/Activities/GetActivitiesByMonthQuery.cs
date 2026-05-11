using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using SharedApplication.Pagination;
using SharedApplication.Times;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities
{
    public class GetActivitiesByMonthQuery:IRequest<List<ActivityByMonthResponse>>
    {
        public Guid SiteId { get; set; }
        public int Month { get; set; } = DateTime.Today.Month;
        public int Year { get; set; } = DateTime.Today.Year;
    }

    public class GetActivitiesByMonthQueryHandler : IRequestHandler<GetActivitiesByMonthQuery, List<ActivityByMonthResponse>>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetActivitiesByMonthQueryHandler> _logger;

        public GetActivitiesByMonthQueryHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetActivitiesByMonthQueryHandler> logger)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<List<ActivityByMonthResponse>> Handle(GetActivitiesByMonthQuery request, CancellationToken cancellationToken)
        {
            

            var items = await _activities.GetMany(e => e.SiteId == request.SiteId
                                                    && e.StartIn.Value.Month == request.Month
                                                    && e.StartIn.Value.Year == request.Year
                                                    
                                                    );

            var result = items
                .OrderByDescending(e => e.StartIn)
                .GroupBy(e => e.StartIn!.Value)
                .Select(e =>
                {
                    return new ActivityByMonthResponse
                    {
                        Date = e.Key.Date,
                        ActivityCount = e.Count()
                    };
                })
                .ToList();



            return result;
        }
    }
}
