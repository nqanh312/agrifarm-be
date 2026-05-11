using AutoMapper;
using Infrastructure.FarmSite.Contexts;
using MediatR;
using Service.FarmSite.DTOs.Farms;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmSite.Commands.Farms
{
    public class UpdateDistanceCommand : IRequest<FullSiteResponse>
    {
        public Guid Id { get; set; }
        public NotifyDistanceRequest Site {  get; set; }

    }

    public class UpdateDistanceCommandHandler : IRequestHandler<UpdateDistanceCommand, FullSiteResponse>
    {

        private readonly ISQLRepository<SiteContext, Site> _sites;
        private readonly IUnitOfWork<SiteContext> _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateDistanceCommandHandler> _logger;

        public UpdateDistanceCommandHandler(IUnitOfWork<SiteContext> context,
            ISQLRepository<SiteContext, Site> sites,
            IMapper mapper,
            ILogger<UpdateDistanceCommandHandler> logger)
        {
            _context = context;
            _sites = sites;
            _mapper = mapper;
            _logger = logger;
        }

        

        public async Task<FullSiteResponse> Handle(UpdateDistanceCommand request, CancellationToken cancellationToken)
        {
            var item = await _sites.GetOne(e => e.Id == request.Id);

            if(item == null)
            {
                throw new NotFoundException("Site not exist");
            }

            item.NotiDistance = request.Site.Distance;
            item.NotiUnit = request.Site.Unit;

            await _sites.UpdateAsync(item);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<FullSiteResponse>(item);
        }
    }
}
