using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.DTOs.Activities.Participants;
using SharedApplication.Pagination;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Users;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities.Sub
{
    public class FindParticipantsQuery: IRequest<PagedList<ParticipantResponse>>
    {
        public string Key { get; set; }
        public Guid SiteId { get; set; }
        public PaginationRequest Pagination { get; set; } = new();
    }

    public class FindParticipantsQueryHandler : IRequestHandler<FindParticipantsQuery, PagedList<ParticipantResponse>>
    {
        private ISQLRepository<CultivationContext, BaseComponent> _components;
        private ISQLRepository<CultivationContext, MinimalUserInfo> _parties;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<FindParticipantsQueryHandler> _logger;

        public FindParticipantsQueryHandler(ISQLRepository<CultivationContext, BaseComponent> components,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<FindParticipantsQueryHandler> logger,
            ISQLRepository<CultivationContext, MinimalUserInfo> parties)
        {
            _components = components;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _parties = parties;
        }
        public async Task<PagedList<ParticipantResponse>> Handle(FindParticipantsQuery request, CancellationToken cancellationToken)
        {
            var rs  = await _parties.GetMany(e=> e.FullName!.ToLower()
                                            .Contains(request.Key.ToLower()) && e.SiteId == request.SiteId
                                            
                                            );
            
            return PagedList<ParticipantResponse>.ToPagedList(
                _mapper.Map<List<ParticipantResponse>>(rs),
                request.Pagination.PageNumber,
                request.Pagination.PageSize
            );
        }
    }
}
