using AutoMapper;
using EventBus;
using EventBus.Defaults;
using EventBus.Events.Messages;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Additions;
using SharedDomain.Defaults;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Additions
{
    public class CreateTrainingAdditionCommand : IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
        public TrainingActionCreateRequest Detail { get; set; }
    }

    public class CreateTrainingAdditionCommandHandler : IRequestHandler<CreateTrainingAdditionCommand, Guid>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, BaseComponent> _components;
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateTrainingAdditionCommandHandler> _logger;
        private IBus _bus;

        public CreateTrainingAdditionCommandHandler(
            ISQLRepository<CultivationContext, Activity> activities,
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateTrainingAdditionCommandHandler> logger,
            ISQLRepository<CultivationContext, BaseComponent> components,
            IBus bus)
        {
            _activities = activities;
            _additions = additions;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _components = components;
            _bus = bus;
        }

        public async Task<Guid> Handle(CreateTrainingAdditionCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e => e.Id == request.ActivityId
                                               && e.SiteId == request.SiteId
                                               && e.Participants
                                               .Any(x =>
                                                   !x.IsDeleted
                                                   && x.ParticipantId == request.UserId
                                                   && x.AcceptState != DecisonOption.No
                                                   ), ls => ls
                                               .Include(x => x.Participants));

            if(act == null)
            {
                throw new BadRequestException();
            }

            var item = new TrainingDetail
            {
                ActivityId = request.ActivityId,
                ExpertId = request.Detail.ExpertId,
                AdditionType = AdditionType.Training,
                Description = request.Detail.Description,
                Title = act.Title,
            };
            act.Tag = ActivitiTagType.Training;

            await _additions.AddAsync(item);
            await _activities.UpdateAsync(act);
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;
        }
    }
}
