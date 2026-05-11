using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Experts;
using SharedDomain.Entities.Training;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Experts
{
    public class UpdateExpertCommand : IRequest<FullExpertResponse>
    {
        public Guid Id { get; set; }
        public ExpertRequest Expert { get; set; }
    }

    public class UpdateExpertCommandHandler : IRequestHandler<UpdateExpertCommand, FullExpertResponse>
    {
        private ISQLRepository<CultivationContext, ExpertInfo> _experts;
        private IUnitOfWork<CultivationContext> _unit;
        private IMapper _mapper;
        private ILogger<UpdateExpertCommandHandler> _logger;

        public UpdateExpertCommandHandler(ISQLRepository<CultivationContext, ExpertInfo> experts,
            IMapper mapper,
            ILogger<UpdateExpertCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit)
        {
            _experts = experts;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<FullExpertResponse> Handle(UpdateExpertCommand request, CancellationToken cancellationToken)
        {
            var item = await _experts.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            _mapper.Map(request.Expert, item);

            await _experts.UpdateAsync(item);

            await _unit.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FullExpertResponse>(item);
        }
    }
}
