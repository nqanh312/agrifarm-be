using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Products
{
    public class UpdateProductStateCommand: IRequest<Guid>
    {
        public Guid Id { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
    }

    public class UpdateProductStateCommandHandler : IRequestHandler<UpdateProductStateCommand, Guid>
    {

        private ISQLRepository<CultivationContext, FarmProduct> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<UpdateProductStateCommandHandler> _logger;

        public UpdateProductStateCommandHandler(ISQLRepository<CultivationContext, FarmProduct> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<UpdateProductStateCommandHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }
        public async Task<Guid> Handle(UpdateProductStateCommand request, CancellationToken cancellationToken)
        {
            var item = await _products.GetOne(e => e.Id == request.Id);
            if (item == null)
            {
                throw new BadRequestException();
            }
            item.Quantity += request.Amount;
            item.Unit = request.Unit;

            await _products.UpdateAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);


            return Guid.Empty;
        }
    }
}
