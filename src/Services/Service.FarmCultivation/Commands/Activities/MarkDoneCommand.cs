using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities
{
    public class MarkDoneCommand : IRequest
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
    }

    public class MarkDoneCommandHandler : IRequestHandler<MarkDoneCommand>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<MarkDoneCommandHandler> _logger;
        private IMediator _mediator;

        public MarkDoneCommandHandler(
            ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<MarkDoneCommandHandler> logger,
            IMediator mediator,
            ISQLRepository<CultivationContext, ActivityParticipant> participants)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _mediator = mediator;
            _participants = participants;
        }

        public async Task<Unit> Handle(MarkDoneCommand request, CancellationToken cancellationToken)
        {
            var item = await _activities.GetOne(e => e.Id == request.Id
                                                && e.IsCompleted != true
                                                //&& e.Participants.Any(x => x.ParticipantId == request.UserId)
                                                ,
                                                ls => ls.Include(x => x.Participants)
                                                        .Include(x => x.Addtions)
                                                );

            if (item == null)
            {
                throw new NotFoundException();
            }
            var p = item.Participants.First(e => e.ParticipantId == request.UserId);
            p.IsDone = true;
            

            item.IsCompleted = true;
            item.CompletedAt = DateTime.Now;

            await _activities.UpdateAsync(item);
            await _participants.UpdateAsync(p);
            await _unit.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
