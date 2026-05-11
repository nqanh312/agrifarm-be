using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs;
using Service.FarmCultivation.DTOs.Details;
using Service.FarmCultivation.DTOs.FarmProducts;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities.Actions
{
    public class GetHarvestDetailQuery : IRequest<HarvestDetailResponse>
    {
        public Guid ActivityId { get; set; }


    }

    public class GetHarvestDetailQueryHandler : IRequestHandler<GetHarvestDetailQuery, HarvestDetailResponse>
    {
        private ISQLRepository<CultivationContext, HarvestDetail> _details;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetHarvestDetailQueryHandler> _logger;

        public GetHarvestDetailQueryHandler(
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetHarvestDetailQueryHandler> logger,
            ISQLRepository<CultivationContext, HarvestDetail> details)
        {
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _details = details;
        }

        public async Task<HarvestDetailResponse> Handle(GetHarvestDetailQuery request, CancellationToken cancellationToken)
        {
            var item = await _details.GetOne(e => e.ActivityId == request.ActivityId
                                                && !e.Activity.IsDeleted,
                                                   ls => ls.Include(x => x.Activity)
                                                        .ThenInclude(x=>x.Location)
                                                        .Include(x => x.Production)
                                                        .ThenInclude(x=>x.Product)
                                                    );


            if (item == null)
            {
                throw new NotFoundException();
            }


            return new() { 
                Id = item.ProductionId,
                HarvestDate = item.Production.HarvestTime,
                Total = item.Production.TotalQuantity??0,
                Unit = item.Production.Unit??"kg",
                Product = _mapper.Map<FarmProductResponse>(item.Production.Product),
                Land = _mapper.Map<LandVM>(item.Activity.Location)
            };
        }
    }
}
