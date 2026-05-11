using AutoMapper;
using EventBus.Defaults;
using EventBus.Utils;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities.Participants;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Participants
{
    public class AddActivityParticipantCommand : IRequest<Guid>
    {
        public Guid SenderId { get; set; }
        public Guid ActivityId { get; set; }
        public ParticipantRequest Participant { get; set; }
        public DecisonOption AcceptState { get; set; } = DecisonOption.Waiting;
        public bool IsPassout { get; set; } = false;
        public bool IsNotify { get; set; } = true;

    }

    public class AddActivityParticipantCommandHandler : IRequestHandler<AddActivityParticipantCommand, Guid>
    {
        private IBus _bus;
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<AddActivityParticipantCommandHandler> _logger;

        public AddActivityParticipantCommandHandler(IBus bus,
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<AddActivityParticipantCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit,
            IMapper mapper,
            ISQLRepository<CultivationContext, ActivityParticipant> participants,
            ISQLRepository<CultivationContext, Activity> activities)
        {
            _bus = bus;
            _additions = additions;
            _logger = logger;
            _unit = unit;
            _mapper = mapper;
            _participants = participants;
            _activities = activities;
        }

        public async Task<Guid> Handle(AddActivityParticipantCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e=>e.Id == request.ActivityId 
                                                && (e.Participants.Any(x=>x.ParticipantId == request.SenderId)|| request.IsPassout),
                                                ls=>ls.Include(x=>x.Participants)
                                                );

            if (act == null)
            {
                throw new BadRequestException();
            }

            if(act.Participants.Any(e => e.ParticipantId == request.Participant.Id && !e.IsDeleted && e.AcceptState != DecisonOption.No))
            {
                throw new BadRequestException("This user has already in this activity.");
            }


            var item = new ActivityParticipant
            {
                ActivityId = request.ActivityId,
                AcceptState = request.AcceptState,
                ParticipantId = request.Participant.Id,
                Role = request.Participant.Role.ToString(),
            };

            await _participants.AddAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            if(request.IsNotify)
            {
                await _bus.SendNotify(new()
                {
                    CreatedDate = DateTime.Now,
                    TargetIds = new()
                {
                    request.Participant.Id.ToString()
                },
                    Content = $"Bạn được ủy thác một nhiệm vụ: {act.Title}",
                    ReferenceTo = act.Id.ToString(),
                    Type = NotifyType.Activity

                });
            }
            

            return item.Id;
        }
    }
}
