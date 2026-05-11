using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities;
using Service.FarmCultivation.DTOs.Activities.Materials;
using Service.FarmCultivation.DTOs.Activities.Participants;
using SharedApplication.Times;
using SharedDomain.Defaults;
using SharedDomain.Entities.Schedules;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;
using System.Linq;

namespace Service.FarmCultivation.Queries.Activities
{
    public class GetActivityByIdQuery : IRequest<ActivityResponse>
    {
        public Guid Id { get; set; }
        public Guid UserId {  get; set; }
        public Guid SiteId { get; set; }
        public bool IsPassout { get; set; } = false;
    }

    public class GetActivityByIdQueryHandler : IRequestHandler<GetActivityByIdQuery, ActivityResponse>
    {
        private ISQLRepository<CultivationContext, Activity> _activities;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetActivityByIdQueryHandler> _logger;

        public GetActivityByIdQueryHandler(ISQLRepository<CultivationContext, Activity> activities,
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetActivityByIdQueryHandler> logger)
        {
            _activities = activities;
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
        }

        public async Task<ActivityResponse> Handle(GetActivityByIdQuery request, CancellationToken cancellationToken)
        {

            var item = await _activities.GetOne(e => e.Id == request.Id 
                                                && e.SiteId == request.SiteId
                                                
                                                
                                                , ls => ls
                                                .Include(x => x.Participants)
                                                .ThenInclude(x => x.Participant)
                                                .Include(x=>x.UsingMaterials)
                                                .ThenInclude(x => x.Component)
                                                .Include(x => x.Season)
                                                .Include(x => x.Location)
                                                .Include(x => x.Addtions)
                                                );

            

            if(item == null)
            {
                throw new NotFoundException();
            }
            var p = item.Participants.FirstOrDefault(x => x.ParticipantId == request.UserId
                && !x.IsDeleted
                );

            if (!request.IsPassout 
                && (p== null
                || p.AcceptState == DecisonOption.No)
                )
            {
                throw new NotFoundException();
            }



            var result = _mapper.Map<ActivityResponse>(item);
            result.IsWaiting = item.Participants.Any(e=>e.ParticipantId == request.UserId && e.AcceptState == DecisonOption.Waiting);
            result.Materials = item.UsingMaterials.Select(e=>new MaterialResponse
            {
                Id = e.ComponentId,
                Name = e.Component.Name,
                Resource = e.Component.Resource,
                Unit = e.Unit,
                UseVal = e.UseValue
            }).ToList();
            result.ParticipantsRes = item.Participants.Where(e=>!e.IsDeleted && e.AcceptState != DecisonOption.No)
                .Select(e => new ParticipantResponse
            {
                FullName = e.Participant.FullName,
                Id = e.Participant.Id,
                Role = e.Role,
                IsActive = e.AcceptState == DecisonOption.Yes,
            }).ToList();

            result.EditAble = request.IsPassout;

            if(item.Addtions.Any())
            {
                var add = item.Addtions.First();
                result.Addition = new()
                {
                    AdditionType = add.AdditionType,
                    Id = add.Id
                };
            }
            
            result.Completable = !(item.StartIn<=DateTime.Now && DateTime.Now<=item.EndIn) || item.CompletedAt == null;

            


            return result;
        }
    }
}
