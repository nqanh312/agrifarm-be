using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Documents;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Commands.Documents
{
    public class UpdateDocumentCommand : IRequest<DocumentResponse>
    {
        public Guid Id { get; set; }
        public DocumentRequest Document { get; set; }
    }

    public class UpdateDocumentCommandHandler : IRequestHandler<UpdateDocumentCommand, DocumentResponse>
    {
        private ISQLRepository<SiteContext, Document> _docs;
        private IUnitOfWork<SiteContext> _unit;
        private IMapper _mapper;
        private ILogger<UpdateDocumentCommandHandler> _logger;

        public UpdateDocumentCommandHandler(ISQLRepository<SiteContext, Document> docs,
            IMapper mapper,
            ILogger<UpdateDocumentCommandHandler> logger,
            IUnitOfWork<SiteContext> unit)
        {
            _docs = docs;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<DocumentResponse> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
        {
            var item = await _docs.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            _mapper.Map(request.Document, item);

            await _docs.UpdateAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            return _mapper.Map<DocumentResponse>(item);
        }
    }
}
