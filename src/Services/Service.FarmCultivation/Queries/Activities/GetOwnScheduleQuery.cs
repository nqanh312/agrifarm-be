using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using SharedApplication.Pagination;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities
{
    public class GetOwnScheduleQuery : IRequest<PagedList<ActivityResponse>>
    {
        public PaginationRequest Pagination { get; set; } = new();
        public Guid UserId { get; set; }

    }

    public class GetOwnScheduleQueryHandler : IRequestHandler<GetOwnScheduleQuery, PagedList<ActivityResponse>>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetOwnScheduleQueryHandler> _logger;

        public GetOwnScheduleQueryHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetOwnScheduleQueryHandler> logger)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<PagedList<ActivityResponse>> Handle(GetOwnScheduleQuery request, CancellationToken cancellationToken)
        {
            var items = await _activities.GetMany(
                e => e.Participants.Any(p => p.ParticipantId == request.UserId),
                                                    //&& e.SeasonId == request.SeasonId,
                                                    ls => ls.Include(x => x.Participants)
                                                            .ThenInclude(x => x.Participant)
                                                        .Include(x => x.Season)
                                                        .Include(x => x.Location)
                                                        .Include(x => x.Addtions)
                                                    );

            var result = items.OrderByDescending(e => e.StartIn).ToList()
                        .Select(e =>
                        {
                            var x = _mapper.Map<ActivityResponse>(e);
                            /*x.Addition = _mapper.Map<AdditionResponse>(e.Addtions.FirstOrDefault());
                            x.Workers = _mapper.Map<List<UserResponse>>(e.Participants.Where(p =>
                                        p.Role == ActivityRole.Assignee.ToString())
                                        .Select(p => p.Participant).ToList());
                            x.Inspectors = _mapper.Map<List<UserResponse>>(e.Participants.Where(p =>
                                        p.Role == ActivityRole.Inspector.ToString())
                                        .Select(p => p.Participant).ToList());*/
                            return x;

                        });

            return PagedList<ActivityResponse>.ToPagedList(
                    result,
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }
}
