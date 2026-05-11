using AutoMapper;
using Infrastructure.Supply.Contexts;
using MediatR;
using Service.Supply.DTOs;
using SharedApplication.Pagination;
using SharedDomain.Entities.PreHarvest;
using SharedDomain.Repositories.Base;
using SharedApplication.Times;
using SharedDomain.Defaults;

namespace Service.Supply.Queries.Supplies
{
    public class StaticCostQuery: IRequest<StaticCostResponse>
    {
        public StaticCostRequest Statistic { get; set; }
        public Guid SiteId { get; set; }
    }

    public class StaticCostQueryHandler : IRequestHandler<StaticCostQuery, StaticCostResponse>
    {
        private ISQLRepository<SupplyContext, SupplyDetail> _supplies;
        private IUnitOfWork<SupplyContext> _unit;
        private ILogger<StaticCostQueryHandler> _logger;
        private IMapper _mapper;

        public StaticCostQueryHandler(ISQLRepository<SupplyContext, SupplyDetail> supplies,
            IUnitOfWork<SupplyContext> unit,
            ILogger<StaticCostQueryHandler> logger,
            IMapper mapper)
        {
            _supplies = supplies;
            _unit = unit;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<StaticCostResponse> Handle(StaticCostQuery request, CancellationToken cancellationToken)
        {


            var items = await _supplies.GetMany(e => 
                            e.CreatedDate>request.Statistic.Start 
                            && e.CreatedDate < request.Statistic.End
                            && e.SiteId == request.SiteId
                            );

            var max = items.Max(e=> ((double)e.UnitPrice*e.Quantity));
            var sum = items.Select(e => ((double)e.UnitPrice * e.Quantity)).Count();
            var prevRate = 0.0;
            var prevStart = DateTime.Today;
            var prevEnd = DateTime.Today;
            var range = request.Statistic.End.GetMonthRange(request.Statistic.Start);
            switch (request.Statistic.ViewBy)
            {
                case Period.Year:
                    prevStart = (request.Statistic.Start.AddYears(-1));
                    prevEnd = request.Statistic.End.AddYears(-1);
                    break;
                case Period.Month:
                    prevStart = (request.Statistic.Start.AddMonths(-1));
                    prevEnd = (request.Statistic.End.AddMonths(-1));
                    break;
                case Period.PrevRange:
                    prevStart = (request.Statistic.Start.AddMonths(-range));
                    prevEnd = (request.Statistic.End.AddMonths(-range));
                    break;
            }

            var prevs = await _supplies.GetMany(e =>
                            e.CreatedDate > prevStart
                            && e.CreatedDate < prevEnd
                            && e.SiteId == request.SiteId
                            );
            var prevSum = prevs.Select(e => ((double)e.UnitPrice * e.Quantity)).Count();


            var dif = (double)(sum - prevSum) / prevSum * 100;


            return new()
            {
                Sum = sum,
                Max = max,
                DifferenceRate = dif
            };
        }
    }
}
