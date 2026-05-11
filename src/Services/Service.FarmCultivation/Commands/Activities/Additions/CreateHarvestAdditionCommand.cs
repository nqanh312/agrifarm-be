using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Additions
{
    public class CreateHarvestAdditionCommand : IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid LocationId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
    }

    public class CreateHarvestAdditionCommandHandler : IRequestHandler<CreateHarvestAdditionCommand, Guid>
    {

        private IBus _bus;
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private ISQLRepository<CultivationContext, ProductionDetail> _productions;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateHarvestAdditionCommandHandler> _logger;

        public CreateHarvestAdditionCommandHandler(IBus bus,
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<CreateHarvestAdditionCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit,
            IMapper mapper,
            ISQLRepository<CultivationContext, Activity> activities,
            ISQLRepository<CultivationContext, CultivationSeason> seasons,
            ISQLRepository<CultivationContext, ProductionDetail> productions)
        {
            _bus = bus;
            _additions = additions;
            _logger = logger;
            _unit = unit;
            _mapper = mapper;
            _activities = activities;
            _seasons = seasons;
            _productions = productions;
        }

        public async Task<Guid> Handle(CreateHarvestAdditionCommand request, CancellationToken cancellationToken)
        {
            

            var production = await _productions.GetOne(e => e.Season.StartIn < DateTime.Now && e.Season.EndIn >= DateTime.Now
                                                            && e.LandId == request.LocationId
                                                            , ls => ls
                                                            .Include(x => x.Season)
                                                            .Include(x => x.Seed)
                                                            .Include(x=>x.Land)
                                );

            if (production == null || production.HarvestTime != null)
            {
                throw new BadRequestException("There no production to harvest");
            }
            var season = production.SeasonId;
            var act = await _activities.GetOne(e => e.Id == request.ActivityId
                                    , ls => ls.Include(x => x.Addtions)
                            );



            if (act == null)
            {
                throw new BadRequestException(
                    //"Each production of a season only have one harvest time"
                    );
            }

            var action = new HarvestDetail
            {
                ActivityId = request.ActivityId,
                AdditionType = AdditionType.Harvest,
                ProductionId = production.Id,

            };

            act.Tag = ActivitiTagType.Harvest;

            await _additions.AddAsync(action);
            await _activities.UpdateAsync(act);
            await _unit.SaveChangesAsync(cancellationToken);


            return
                //act?.Id??
                Guid.Empty;

        }
    }
}
