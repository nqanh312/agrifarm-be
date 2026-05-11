using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities
{
    public class DecideActivityInvitingCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
        public bool Accept { get; set; }
        public Guid SenderId { get; set; }
    }

    public class DecideActivityInvitingCommandHandler : IRequestHandler<DecideActivityInvitingCommand, Guid>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<DecideActivityInvitingCommandHandler> _logger;

        public DecideActivityInvitingCommandHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<DecideActivityInvitingCommandHandler> logger,
            ISQLRepository<CultivationContext, ActivityParticipant> participants)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _participants = participants;
        }

        public async Task<Guid> Handle(DecideActivityInvitingCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e => e.Id == request.Id
                                                && !e.IsCompleted
                                                && (e.Participants.Any(x => x.ParticipantId == request.SenderId 
                                                && !x.IsDeleted 
                                                && x.AcceptState == DecisonOption.Waiting)),
                                                ls => ls.Include(x => x.Participants)
                                                );

            if (act == null)
            {
                throw new NotFoundException();

            }

            var p = act.Participants
                .FirstOrDefault(e=>e.ParticipantId == request.SenderId 
                && !e.IsDeleted);

            
            if (request.Accept)
            {
                p.AcceptState = DecisonOption.Yes;
                await _participants.UpdateAsync(p);
            }
            else
            {

                await _participants.RawDeleteAsync(p);
            }
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;
        }
    }
}
