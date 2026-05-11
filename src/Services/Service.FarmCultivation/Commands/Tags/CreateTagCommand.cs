using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using SharedDomain.Entities.Schedules;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Tags
{
    public class CreateTagCommand : IRequest<Guid>
    {
        public string Tag { get; set; }
    }

    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, Guid>
    {
        private ISQLRepository<CultivationContext, Tag> _tags;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<CreateTagCommandHandler> _logger;

        public CreateTagCommandHandler(ISQLRepository<CultivationContext, Tag> tags,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<CreateTagCommandHandler> logger)
        {
            _tags = tags;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {
            var item = new Tag
            {
                Title = request.Tag
            };

            await _tags.AddAsync(item);
            await _unit.SaveChangesAsync(cancellationToken);

            return item.Id;
        }
    }
}
