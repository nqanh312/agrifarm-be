using AutoMapper;
using Infrastructure.FarmCultivation.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.FarmCultivation.DTOs.Details;
using SharedDomain.Entities.Schedules.Additions;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.FarmCultivation.Queries.Activities.Actions
{
    public class GetTreatmentDetailQuery : IRequest<TreatmentDetailResponse>
    {
        public Guid ActivityId { get; set; }


    }

    public class GetTreatmentDetailQueryHandler : IRequestHandler<GetTreatmentDetailQuery, TreatmentDetailResponse>
    {
        private ISQLRepository<CultivationContext, TreatmentDetail> _details;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetTreatmentDetailQueryHandler> _logger;

        public GetTreatmentDetailQueryHandler(
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetTreatmentDetailQueryHandler> logger,
            ISQLRepository<CultivationContext, TreatmentDetail> details)
        {
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _details = details;
        }

        public async Task<TreatmentDetailResponse> Handle(GetTreatmentDetailQuery request, CancellationToken cancellationToken)
        {
            var item = await _details.GetOne(e => e.ActivityId == request.ActivityId
                                                && !e.Activity.IsDeleted,
                                                   ls => ls.Include(x => x.Activity)
                                                        .Include(x => x.Component)
                                                    );


            if (item == null)
            {
                throw new NotFoundException();
            }


            return _mapper.Map<TreatmentDetailResponse>(item);
        }
    }
}
