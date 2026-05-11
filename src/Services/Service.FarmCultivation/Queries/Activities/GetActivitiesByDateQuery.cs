using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using SharedApplication.Times;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities
{
    public class GetActivitiesByDateQuery : IRequest<List<ActivityResponse>>
    {
        public DateTime? Date { get; set; } = DateTime.Today;
        public Guid SiteId { get; set; }
    }

    public class GetActivitiesByDateQueryHandler : IRequestHandler<GetActivitiesByDateQuery, List<ActivityResponse>>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetActivitiesByDateQueryHandler> _logger;

        public GetActivitiesByDateQueryHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetActivitiesByDateQueryHandler> logger)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<List<ActivityResponse>> Handle(GetActivitiesByDateQuery request, CancellationToken cancellationToken)
        {
            var x = request.Date.Value.ToString("dd/MM/yyyy");

            var items = await _activities.GetMany(e => e.SiteId == request.SiteId
                                             && e.StartIn!.Value.Date == request.Date.Value.Date
                                            
                                                    ,ls => ls
                                                    //.Include(x => x.Participants)
                                                            //.ThenInclude(x => x.Participant)
                                                        .Include(x => x.Season)
                                                        .Include(x => x.Location)
                                                        .Include(x => x.Addtions)
                                                    );

            

            var result = items.OrderBy(e => e.StartIn).ToList();
            




            return _mapper.Map<List<ActivityResponse>>(result);
        }
    }
}
