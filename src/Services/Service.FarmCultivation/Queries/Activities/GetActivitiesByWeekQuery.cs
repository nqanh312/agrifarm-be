using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.DTOs.Activities.Materials;
using Service.FarmCultivation.DTOs.Activities.Participants;
using SharedApplication.Times;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities
{
    public class GetActivitiesByWeekQuery : IRequest<List<ActivityResponse>>
    {
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
    }

    public class GetActivitiesByWeekQueryHandler : IRequestHandler<GetActivitiesByWeekQuery, List<ActivityResponse>>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetActivitiesByWeekQueryHandler> _logger;

        public GetActivitiesByWeekQueryHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetActivitiesByWeekQueryHandler> logger)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<List<ActivityResponse>> Handle(GetActivitiesByWeekQuery request, CancellationToken cancellationToken)
        {
            var start = DateTime.Today.GetFirstDayOfWeek();

            var items = await _activities.GetMany(e => e.SiteId == request.SiteId
                                                    //&& e.StartIn>= start && e.StartIn<= start.AddDays(7)
                                                    && e.Participants
                                                    .Any(x=>x.ParticipantId == request.UserId
                                                        && !x.IsDeleted && x.AcceptState == DecisonOption.Yes
                                                    )
                                                    ,
                                                    ls => ls.Include(x => x.Participants)
                                                            .ThenInclude(x => x.Participant)
                                                        .Include(x => x.Season)
                                                        .Include(x => x.Location)
                                                        .Include(x => x.Addtions)
                                                    );

            var result = items.OrderBy(e => e.StartIn).ToList();
            

            var response = result.Select(item =>
            {
                var rs = _mapper.Map<ActivityResponse>(item);
                rs.IsWaiting = item.Participants.Any(e => e.ParticipantId == request.UserId && e.AcceptState == DecisonOption.Waiting);
                rs.Materials = item.UsingMaterials.Select(e => new MaterialResponse
                {
                    Id = e.ComponentId,
                    Name = e.Component.Name,
                    Resource = e.Component.Resource,
                    Unit = e.Unit,
                    UseVal = e.UseValue
                }).ToList();
                rs.ParticipantsRes = item.Participants.Where(e => !e.IsDeleted).Select(e => new ParticipantResponse
                {
                    FullName = e.Participant.FullName,
                    Id = e.Participant.Id,
                    Role = e.Role,
                    IsActive = e.AcceptState == DecisonOption.Yes,
                }).ToList();

                rs.EditAble = false;

                if (item.Addtions.Any())
                {
                    var add = item.Addtions.First();
                    rs.Addition = new()
                    {
                        AdditionType = add.AdditionType,
                        Id = add.Id
                    };
                }

                return rs;
            });

            return _mapper.Map<List<ActivityResponse>>(result);
        }
    }
}
