using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Documents;
using SharedApplication.Pagination;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Queries.Documents
{
    public class GetDocumentsQuery : IRequest<PagedList<DocumentResponse>>
    {
        public PaginationRequest Pagination { get; set; } = new();
        public Guid SiteId { get; set; }
        public string Key { get; set; }
    }

    public class GetDocumentsQueryHandler : IRequestHandler<GetDocumentsQuery, PagedList<DocumentResponse>>
    {

        private ISQLRepository<SiteContext, Document> _waters;
        private IUnitOfWork<SiteContext> _unit;
        private IMapper _mapper;
        private ILogger<GetDocumentsQueryHandler> _logger;

        public GetDocumentsQueryHandler(ISQLRepository<SiteContext, Document> waters,
            IMapper mapper,
            ILogger<GetDocumentsQueryHandler> logger,
            IUnitOfWork<SiteContext> unit)
        {
            _waters = waters;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<PagedList<DocumentResponse>> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            var items = await _waters.GetMany(e => e.SiteId == request.SiteId && e.Title.Contains(request.Key));


            return PagedList<DocumentResponse>.ToPagedList(
                    _mapper.Map<List<DocumentResponse>>(items),
                    request.Pagination.PageNumber,
                    request.Pagination.PageSize
                );
        }
    }
}
