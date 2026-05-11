using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Documents;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Commands.Documents
{
    public class AddDocumentCommand : IRequest<DocumentResponse>
    {
        public DocumentRequest Document { get; set; }
        public Guid SiteId { get; set; }
    }

    public class AddDocumentCommandHandler : IRequestHandler<AddDocumentCommand, DocumentResponse>
    {
        private ISQLRepository<SiteContext, Document> _docs;
        private IUnitOfWork<SiteContext> _unit;
        private IMapper _mapper;
        private ILogger<AddDocumentCommandHandler> _logger;

        public AddDocumentCommandHandler(ISQLRepository<SiteContext, Document> docs,
            IMapper mapper,
            ILogger<AddDocumentCommandHandler> logger,
            IUnitOfWork<SiteContext> unit)
        {
            _docs = docs;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<DocumentResponse> Handle(AddDocumentCommand request, CancellationToken cancellationToken)
        {
            

            var item = _mapper.Map<Document>(request.Document);
            item.SiteId = request.SiteId;

            await _docs.AddAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            return _mapper.Map<DocumentResponse>(item);
        }
    }
}
