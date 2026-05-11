using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using SharedDomain.Entities.Schedules.Cultivations;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.Commands.Products;
using Service.FarmCultivation.DTOs.Productions;

namespace Service.FarmCultivation.Commands.Productions
{
    public class HarvestProductCommand : IRequest
    {
        public Guid Id { get; set; }
        public HarvestRequest Harvest { get; set; }
    }

    public class HarvestProductCommandHandler : IRequestHandler<HarvestProductCommand, Unit>
    {
        private ISQLRepository<CultivationContext, ProductionDetail> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<HarvestProductCommandHandler> _logger;
        private IMediator _mediator;

        public HarvestProductCommandHandler(ISQLRepository<CultivationContext, ProductionDetail> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<HarvestProductCommandHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons,
            ISQLRepository<CultivationContext, Activity> activities,
            IMediator mediator)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
            _activities = activities;
            _mediator = mediator;
        }

        public async Task<Unit> Handle(HarvestProductCommand request, CancellationToken cancellationToken)
        {
            /*var act = await _activities.GetOne(e => e.Id == request.Harvest.ActivityId);
            var existAction = await _seasons.GetMany(e => e.Activities.Any(x => x.Addtions.Any())
                                                , ls => ls
                                                .Include(x => x.Activities)
                                                .ThenInclude(x => x.Addtions)
                                                );*/

            var item = await _products.GetOne(e => e.Id == request.Id
                                                //&& !e.Season.IsDeleted,
                                                //ls => ls.Include(x => x.Season)
                                                );

            if (item == null)
            {
                throw new NotFoundException("Invalid Request");
            }
            /*
            TODO:
                - Process measure unit
            */

            item.TotalQuantity = request.Harvest.Output;
            item.Unit = request.Harvest.Unit;
            item.HarvestTime = DateTime.Now;

            await _mediator.Send(new UpdateProductStateCommand
            {
                Amount = request.Harvest.Output??0,
                Id = item.ProductId,
                Unit = request.Harvest.Unit
            });
            await _products.UpdateAsync(item);
            await _unit.SaveChangesAsync();

            return Unit.Value;
            //_mapper.Map<ProductResponse>(item);
        }
    }
}
