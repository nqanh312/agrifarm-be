using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Documents;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Queries.Documents
{
    public class GetDocumentByIdQuery : IRequest<DocumentResponse>
    {
        public Guid Id { get; set; }
    }

    public class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQuery, DocumentResponse>
    {
        private ISQLRepository<SiteContext, Document> _docs;
        private IUnitOfWork<SiteContext> _unit;
        private IMapper _mapper;
        private ILogger<GetDocumentByIdQueryHandler> _logger;

        public GetDocumentByIdQueryHandler(ISQLRepository<SiteContext, Document> docs,
            IMapper mapper,
            ILogger<GetDocumentByIdQueryHandler> logger,
            IUnitOfWork<SiteContext> unit)
        {
            _docs = docs;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }


        public async Task<DocumentResponse> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _docs.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist!");
            }


            return _mapper.Map<DocumentResponse>(item);
        }
    }
}
