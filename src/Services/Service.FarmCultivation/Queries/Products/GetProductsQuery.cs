using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.FarmProducts;
using SharedApplication.Pagination;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Products
{
    public class GetProductsQuery : IRequest<PagedList<FarmProductResponse>>
    {
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
        public string Key { get; set; }
    }

    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedList<FarmProductResponse>>
    {
        private ISQLRepository<CultivationContext, FarmProduct> _products;
        private ISQLRepository<CultivationContext, CultivationSeason> _seasons;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetProductsQueryHandler> _logger;

        public GetProductsQueryHandler(ISQLRepository<CultivationContext, FarmProduct> products,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetProductsQueryHandler> logger,
            ISQLRepository<CultivationContext, CultivationSeason> seasons)
        {
            _products = products;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _seasons = seasons;
        }

        public async Task<PagedList<FarmProductResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {


            var items = await _products.GetMany(e => e.SiteId == request.SiteId
                                                && e.Name.ToLower().Contains(request.Key),
                                                ls => ls
                                                    .Include(x => x.FromSeed));


            return PagedList<FarmProductResponse>.ToPagedList(
                    _mapper.Map<List<FarmProductResponse>>(items),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }



}
