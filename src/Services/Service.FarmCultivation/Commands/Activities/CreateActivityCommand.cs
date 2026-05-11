using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.Commands.Activities.Additions;
using Service.FarmCultivation.Commands.Activities.Participants;
using Service.FarmCultivation.DTOs.Activities;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities
{
    public class CreateActivityCommand : IRequest<ActivityResponse>
    {
        public ActivityCreateRequest Activity { get; set; }
        public Guid SiteId { get; set; }
        public Guid AssignerId { get; set; }

    }

    public class CreateActivityCommandHandler : IRequestHandler<CreateActivityCommand, ActivityResponse>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateActivityCommandHandler> _logger;
        private IMediator _mediator;

        public CreateActivityCommandHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateActivityCommandHandler> logger,
            IMediator mediator,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _mediator = mediator;
            _seasons = seasons;
        }

        public async Task<ActivityResponse> Handle(CreateActivityCommand request, CancellationToken cancellationToken)
        {
            var item = _mapper.Map<Activity>(request.Activity);
            item.SiteId = request.SiteId;
            item.StartIn = request.Activity.Duration[0];
            item.EndIn = request.Activity.Duration[1];

            var season = await _seasons.GetOne(e=>e.StartIn <= item.StartIn && e.EndIn> item.StartIn);
            if (season == null)
            {
                throw new BadRequestException("Start time not match any seasons.");
            }
            if(season.EndIn< item.EndIn)
            {
                throw new BadRequestException($"End time over {season.Title} ({season.StartIn.Year}).");
            }

            item.SeasonId = season.Id;
            item.Tag = ActivitiTagType.Common;
            

            await _activities.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);
            await _mediator.Send(new AddActivityParticipantCommand
            {
                ActivityId = item.Id,
                AcceptState = DecisonOption.Yes,
                Participant = new()
                {
                    Role = ActivityRole.Assigner,
                    
                        Id = request.AssignerId,

                },
                SenderId = request.AssignerId,
                IsPassout = true,
                IsNotify = false,
            });
            

            return _mapper.Map<ActivityResponse>(item);

        }
    }

}
