using AutoMapper;

using Infrastructure.Water.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

using Service.Water.DTOs;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Soil.Command
{
    public class SetPositionCommand: IRequest<WaterResponse>
    {
        public Guid SiteId { get; set; }
        public Guid WaterId { get; set; }
        public List<PositionPoint> Positions { get; set; } = new();
    }

    public class SetPositionCommandHandler : IRequestHandler<SetPositionCommand, WaterResponse>
    {

        private readonly ISQLRepository<FarmWaterContext, FarmWater> _water;
        private readonly IUnitOfWork<FarmWaterContext> _unit;
        private readonly IMapper _mapper;
        private readonly ILogger<SetPositionCommandHandler> _logger;

        public SetPositionCommandHandler(IUnitOfWork<FarmWaterContext> context,
            ISQLRepository<FarmWaterContext, FarmWater> waters,
            IMapper mapper,
            ILogger<SetPositionCommandHandler> logger)
        {
            _unit = context;
            _water = waters;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<WaterResponse> Handle(SetPositionCommand request, CancellationToken cancellationToken)
        {
            var water = await _water.GetOne(
                e => e.SiteId == request.SiteId && e.Id == request.WaterId,
                ls => ls.Include(x=>x.Site)
                );
            if (water == null)
            {
                throw new NotFoundException("Land not exist");
            }

            if (request.Positions.Any())
            {
                water.Positions = request.Positions;

                await _water.UpdateAsync(water);

                await _unit.SaveChangesAsync(cancellationToken);
            }



            return _mapper.Map<WaterResponse>(water);
        }
    }
}
