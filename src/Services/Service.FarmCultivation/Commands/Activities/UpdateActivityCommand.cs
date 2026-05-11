using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Activities;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities
{
    public class UpdateActivityCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
        public ActivityInfoRequest Activity { get; set; }
    }

    public class UpdateActivityCommandHandler : IRequestHandler<UpdateActivityCommand, Guid>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<UpdateActivityCommandHandler> _logger;

        public UpdateActivityCommandHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<UpdateActivityCommandHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<Guid> Handle(UpdateActivityCommand request, CancellationToken cancellationToken)
        {
            var act = await _activities.GetOne(e=>e.Id == request.Id);
            if (act == null)
            {
                throw new NotFoundException();

            }
            act.StartIn = request.Activity.Duration[0];
            act.EndIn = request.Activity.Duration[1];

            var season = await _seasons.GetOne(e => e.StartIn <= act.StartIn && e.EndIn > act.StartIn);
            if (season == null)
            {
                throw new BadRequestException("Start time not match any seasons.");
            }
            if (season.EndIn < act.EndIn)
            {
                throw new BadRequestException($"End time over {season.Title} ({season.StartIn.Year}).");
            }

            act.SeasonId = season.Id;
            act.Notes = request.Activity.Notes;

            await _activities.UpdateAsync(act);

            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;
            
        }
    }
}
