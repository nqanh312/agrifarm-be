using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Activities.Locations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Materials
{
    public class RemoveMaterialCommand : IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
        public Guid MaterialId { get; set; }

    }

    public class RemoveMaterialCommandHandler : IRequestHandler<RemoveMaterialCommand, Guid>
    {
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, ActivityMaterial> _materials;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<RemoveMaterialCommandHandler> _logger;

        public RemoveMaterialCommandHandler(
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<RemoveMaterialCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit,
            IMapper mapper,
            ISQLRepository<CultivationContext, ActivityParticipant> participants,
            ISQLRepository<CultivationContext, Activity> activities,
            ISQLRepository<CultivationContext, ActivityMaterial> materials)
        {
            _additions = additions;
            _logger = logger;
            _unit = unit;
            _mapper = mapper;
            _participants = participants;
            _activities = activities;
            _materials = materials;
        }

        public async Task<Guid> Handle(RemoveMaterialCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e => e.Id == request.ActivityId && e.SiteId == request.SiteId);
            var id = act?.Id ?? Guid.Empty;
            var mat = await _materials.GetOne(e => e.ComponentId == request.MaterialId && e.ActivityId == id);
            
            if (mat == null)
            {
                throw new BadRequestException();
            }


            await _materials.RawDeleteAsync(mat);
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;

        }
    }
}
