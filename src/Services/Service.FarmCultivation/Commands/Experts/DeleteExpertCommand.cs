using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using SharedDomain.Entities.Training;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Experts
{
    public class DeleteExpertCommand : IRequest<Guid>
    {
        public Guid Id { get; set; }
    }

    public class DeleteExpertCommandHandler : IRequestHandler<DeleteExpertCommand, Guid>
    {
        private ISQLRepository<CultivationContext, ExpertInfo> _experts;
        private IUnitOfWork<CultivationContext> _unit;
        private IMapper _mapper;
        private ILogger<DeleteExpertCommandHandler> _logger;

        public DeleteExpertCommandHandler(ISQLRepository<CultivationContext, ExpertInfo> experts,
            IMapper mapper,
            ILogger<DeleteExpertCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit)
        {
            _experts = experts;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<Guid> Handle(DeleteExpertCommand request, CancellationToken cancellationToken)
        {
            /*
            TODO:
                - switch between soft and raw
            */

            var item = await _experts.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            await _experts.SoftDeleteAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            return item.Id;
        }
    }
}
