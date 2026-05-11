using AutoMapper;
using Infrastructure.Soil.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.Soil.DTOs;
using SharedDomain.Entities.FarmComponents;
using SharedDomain.Entities.FarmComponents.Common;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.Soil.Command
{
    public class UpdatePropertiesLandCommand : IRequest<LandResponse>
    {
        public Guid SoilId { get; set; }

        public List<PropertyValue> Properties { get; set; }
    }

    public class UpdatePropertiesLandCommandHandler : IRequestHandler<UpdatePropertiesLandCommand, LandResponse>
    {
        private ISQLRepository<FarmSoilContext, FarmSoil> _lands;
        private ISQLRepository<FarmSoilContext, ComponentProperty> _properties;
        private IUnitOfWork<FarmSoilContext> _unit;
        private ILogger<UpdatePropertiesLandCommandHandler> _logger;
        private IMapper _mapper;
   

        public UpdatePropertiesLandCommandHandler(ISQLRepository<FarmSoilContext, FarmSoil> lands,
            IUnitOfWork<FarmSoilContext> unit,
            ILogger<UpdatePropertiesLandCommandHandler> logger,
            IMapper mapper,
            ISQLRepository<FarmSoilContext, ComponentProperty> properties)
        {
            _lands = lands;
            _unit = unit;
            _logger = logger;
            _mapper = mapper;
        
            _properties = properties;
        }

        public async Task<LandResponse> Handle(UpdatePropertiesLandCommand request, CancellationToken cancellationToken)
        {
            
            var item = await _lands.GetOne(e=>e.Id == request.SoilId,
                                            ls => ls.Include(x=>x.Properties)
                                            );

            if(item == null)
            {
                throw new NotFoundException("Land not exist");
            }

            var old = item.Properties;
            await _properties.RawDeleteBatchAsync(old);

            item.Properties = _mapper.Map<List<ComponentProperty>>(request.Properties);

            await _properties.AddBatchAsync(item.Properties);
            await _unit.SaveChangesAsync(cancellationToken);

           

            return _mapper.Map<LandResponse>(item);
        }
    }

}
