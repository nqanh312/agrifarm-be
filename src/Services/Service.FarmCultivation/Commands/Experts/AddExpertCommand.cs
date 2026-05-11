using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Experts;
using SharedDomain.Entities.Training;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Experts
{
    public class AddExpertCommand : IRequest<ExpertResponse>
    {
        public ExpertRequest Expert { get; set; }
        public Guid SiteId { get; set; }
    }

    public class AddExpertCommandHandler : IRequestHandler<AddExpertCommand, ExpertResponse>
    {
        private ISQLRepository<CultivationContext, ExpertInfo> _experts;
        private IUnitOfWork<CultivationContext> _unit;
        private IMapper _mapper;
        private ILogger<AddExpertCommandHandler> _logger;

        public AddExpertCommandHandler(ISQLRepository<CultivationContext, ExpertInfo> experts,
            IMapper mapper,
            ILogger<AddExpertCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit)
        {
            _experts = experts;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<ExpertResponse> Handle(AddExpertCommand request, CancellationToken cancellationToken)
        {
            /*TODO:
                - check for super admin
                - check integrated with Expert info
            */

            var item = _mapper.Map<ExpertInfo>(request.Expert);
            item.SiteId = request.SiteId;
            item.Certificates = new();

            await _experts.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);

            return _mapper.Map<ExpertResponse>(item);
        }
    }
}
