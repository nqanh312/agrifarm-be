using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using Service.FarmCultivation.Commands.Activities.Participants;
using Service.FarmCultivation.DTOs.Activities.Locations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Locations
{
    public class SetLocationCommand: IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
        public LocationRequest Location { get; set; }

    }

    public class SetLocationCommandHandler : IRequestHandler<SetLocationCommand, Guid>
    {
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<SetLocationCommandHandler> _logger;

        public SetLocationCommandHandler(
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<SetLocationCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit,
            IMapper mapper,
            ISQLRepository<CultivationContext, ActivityParticipant> participants,
            ISQLRepository<CultivationContext, Activity> activities)
        {
            _additions = additions;
            _logger = logger;
            _unit = unit;
            _mapper = mapper;
            _participants = participants;
            _activities = activities;
        }

        public async Task<Guid> Handle(SetLocationCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e => e.Id == request.ActivityId && e.SiteId == request.SiteId);
            var id = act?.Id ?? Guid.Empty;

            if (act == null)
            {
                throw new BadRequestException();
            }

            act.LocationId = request.Location.Id;

            await _activities.UpdateAsync(act);
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;

        }
    }

}
