using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Activities.Locations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Locations
{
    public class RemoveLocationCommand : IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
        public Guid LocationId { get; set; }

    }

    public class RemoveLocationCommandHandler : IRequestHandler<RemoveLocationCommand, Guid>
    {
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<RemoveLocationCommandHandler> _logger;

        public RemoveLocationCommandHandler(
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<RemoveLocationCommandHandler> logger,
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

        public async Task<Guid> Handle(RemoveLocationCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e => e.Id == request.ActivityId && e.SiteId == request.SiteId);
            if (act == null)
            {
                throw new BadRequestException();
            }

            act.LocationId = null;

            await _activities.UpdateAsync(act);
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;

        }
    }
}
