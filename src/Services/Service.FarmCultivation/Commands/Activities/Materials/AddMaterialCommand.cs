using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Activities.Materials;
using SharedDomain.Entities.Schedules;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Commands.Activities.Materials
{
    public class AddMaterialCommand : IRequest<Guid>
    {
        public Guid ActivityId { get; set; }
        public Guid UserId { get; set; }
        public Guid SiteId { get; set; }
        public MaterialRequest Material { get; set; }

    }

    public class AddMaterialCommandHandler : IRequestHandler<AddMaterialCommand, Guid>
    {
        private ISQLRepository<CultivationContext, AdditionOfActivity> _additions;
        private ISQLRepository<CultivationContext, ActivityMaterial> _materials;
        private ISQLRepository<CultivationContext, Activity> _acts;
        private ISQLRepository<CultivationContext, ActivityParticipant> _participants;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<AddMaterialCommandHandler> _logger;
        public AddMaterialCommandHandler(
            ISQLRepository<CultivationContext, AdditionOfActivity> additions,
            ILogger<AddMaterialCommandHandler> logger,
            IUnitOfWork<CultivationContext> unit,
            IMapper mapper,
            ISQLRepository<CultivationContext, ActivityParticipant> participants,
            ISQLRepository<CultivationContext, Activity> activities,
            ISQLRepository<CultivationContext, Activity> acts,
            ISQLRepository<CultivationContext, ActivityMaterial> materials)
        {
            _additions = additions;
            _logger = logger;
            _unit = unit;
            _mapper = mapper;
            _participants = participants;
            _acts = acts;
            _materials = materials;
        }



        public async Task<Guid> Handle(AddMaterialCommand request, CancellationToken cancellationToken)
        {
            
            var act = await _acts.GetOne(e => e.Id == request.ActivityId && e.SiteId == request.SiteId
                                               , ls => ls.Include(x => x.UsingMaterials));
            if (act == null)
            {
                throw new BadRequestException();
            }
            
            var item  = act.UsingMaterials.FirstOrDefault(e=>e.ComponentId == request.Material.Id);
            if (item == null)
            {
                await _materials.AddAsync(new()
                {
                    ActivityId = request.ActivityId,
                    ComponentId = request.Material.Id,
                    Unit = request.Material.Unit,
                    UseValue = request.Material.UseValue,
                });
            }
            else
            {
                item.UseValue += request.Material.UseValue;
                await _materials.UpdateAsync(item);
            }

            
            await _unit.SaveChangesAsync(cancellationToken);

            return act.Id;

        }
    }

}
