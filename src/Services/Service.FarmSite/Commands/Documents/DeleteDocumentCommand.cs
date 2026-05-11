using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using SharedDomain.Entities.FarmComponents.Others;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Commands.Documents
{
    public class DeleteDocumentCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
    }

    public class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, Guid>
    {
        private ISQLRepository<SiteContext, Document> _docs;
        private IUnitOfWork<SiteContext> _unit;
        private IMapper _mapper;
        private ILogger<DeleteDocumentCommandHandler> _logger;

        public DeleteDocumentCommandHandler(ISQLRepository<SiteContext, Document> docs,
            IMapper mapper,
            ILogger<DeleteDocumentCommandHandler> logger,
            IUnitOfWork<SiteContext> unit)
        {
            _docs = docs;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<Guid> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            /*
            TODO:
                - switch between soft and raw
            */

            var item = await _docs.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            await _docs.SoftDeleteAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            return item.Id;
        }
    }
}
