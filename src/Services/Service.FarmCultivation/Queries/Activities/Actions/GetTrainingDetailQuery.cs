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
    public class GetTrainingDetailQuery : IRequest<TrainingDetailResponse>
    {
        public Guid ActivityId { get; set; }


    }

    public class GetTrainingDetailQueryHandler : IRequestHandler<GetTrainingDetailQuery, TrainingDetailResponse>
    {
        private ISQLRepository<CultivationContext, TrainingDetail> _details;
        private IMapper _mapper;
        private IUnitOfWork<CultivationContext> _unit;
        private ILogger<GetTrainingDetailQueryHandler> _logger;

        public GetTrainingDetailQueryHandler(
            IMapper mapper,
            IUnitOfWork<CultivationContext> unit,
            ILogger<GetTrainingDetailQueryHandler> logger,
            ISQLRepository<CultivationContext, TrainingDetail> details)
        {
            _mapper = mapper;
            _unit = unit;
            _logger = logger;
            _details = details;
        }

        public async Task<TrainingDetailResponse> Handle(GetTrainingDetailQuery request, CancellationToken cancellationToken)
        {
            var item = await _details.GetOne(e => e.ActivityId == request.ActivityId
                                                && !e.Activity.IsDeleted,
                                                   ls => ls.Include(x => x.Activity)
                                                        .Include(x => x.Expert)
                                                    );


            if (item == null)
            {
                throw new NotFoundException();
            }


            return _mapper.Map<TrainingDetailResponse>(item);
        }
    }
}
