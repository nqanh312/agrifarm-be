using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Service.FarmCultivation.DTOs.Experts;
using SharedDomain.Entities.Training;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Experts
{
    public class GetExpertByIdQuery : IRequest<FullExpertResponse>
    {
        public Guid Id { get; set; }
    }

    public class GetExpertByIdQueryHandler : IRequestHandler<GetExpertByIdQuery, FullExpertResponse>
    {

        private ISQLRepository<CultivationContext, ExpertInfo> _experts;
        private IUnitOfWork<CultivationContext> _unit;
        private IMapper _mapper;
        private ILogger<GetExpertByIdQueryHandler> _logger;

        public GetExpertByIdQueryHandler(ISQLRepository<CultivationContext, ExpertInfo> experts,
            IMapper mapper,
            ILogger<GetExpertByIdQueryHandler> logger,
            IUnitOfWork<CultivationContext> unit)
        {
            _experts = experts;
            _mapper = mapper;
            _logger = logger;
            _unit = unit;
        }

        public async Task<FullExpertResponse> Handle(GetExpertByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _experts.GetOne(e => e.Id == request.Id);

            if (item == null)
            {
                throw new NotFoundException("Item not exist");
            }

            return _mapper.Map<FullExpertResponse>(item);
        }
    }
}
