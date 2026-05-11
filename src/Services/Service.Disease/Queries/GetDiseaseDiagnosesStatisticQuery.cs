using AutoMapper;
using Infrastructure.Disease.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.Disease.DTOs;
using SharedDomain.Defaults;
using SharedDomain.Entities.Diagnosis;
using SharedDomain.Repositories.Base;

namespace Service.Disease.Queries
{
    public class GetDiseaseDiagnosesStatisticQuery : IRequest<DiseaseDiagnosesStatisticDTO>
    {
        public string? month { get; set; }
        public string? year { get; set; }

    }

    public class GetDiseaseDiagnosesStatisticQueryHandler : IRequestHandler<GetDiseaseDiagnosesStatisticQuery, DiseaseDiagnosesStatisticDTO>
    {

        private ISQLRepository<DiseaseContext, DiseaseDiagnosis> _repo;
        private readonly IMapper _mapper;

        public GetDiseaseDiagnosesStatisticQueryHandler(IMapper mapper, ISQLRepository<DiseaseContext, DiseaseDiagnosis> repo)
        {
            _mapper = mapper;
            _repo = repo;
        }

        public async Task<DiseaseDiagnosesStatisticDTO> Handle(GetDiseaseDiagnosesStatisticQuery request, CancellationToken cancellationToken)
        {
            // Query data
            var rs = await _repo.GetMany();

            DateTime dateFrom, dateTo, dateFromPast, dateToPast;

            int numOfDiagnostic = 0;
            int numOfDiagnosticPast = 0;
            int numOfPendingFeedback = 0;
            int numOfPendingFeedbackPast = 0;

            int year = Int32.Parse(request.year!);

            if (request.month == null)
            {
                dateFrom = new DateTime(year, 1, 1);
                dateTo = new DateTime(year, 12, 31);

                dateFromPast = new DateTime(year - 1, 1, 1);
                dateToPast = new DateTime(year - 1, 12, 31);
            }
            else
            {
                int month = request.month != null ? Int32.Parse(request.month) : 0;
                dateFrom = new DateTime(year, month, 1);
                dateTo = dateFrom.AddMonths(1).AddSeconds(-1);

                dateFromPast = new DateTime(year, month - 1, 1);
                dateToPast = dateFromPast.AddMonths(1).AddSeconds(-1);
            }

            if (rs != null)
            {
                // now - diagnostics
                var filteredRs = rs.Where(k => k.CreatedDate >= dateFrom && k.CreatedDate <= dateTo).ToList();
                var groupedRs = filteredRs.GroupBy(k => new { k.LandId, k.Description });
                int numOfGroups = groupedRs.Count();

                //now - feedback
                var filteredRsPendingFeedback = rs.Where(k => k.CreatedDate >= dateFrom && k.CreatedDate <= dateTo && k.FeedbackStatus == FeedbackStatus.Pending).ToList();
                var groupedRsPendingFeedback = filteredRsPendingFeedback.GroupBy(k => new { k.LandId, k.Description });
                int numOfGroupsPendingFeedback = groupedRsPendingFeedback.Count();

                //past - diagnostic
                var filteredRsPast = rs.Where(k => k.CreatedDate >= dateFromPast && k.CreatedDate <= dateToPast).ToList();
                var groupedRsPast = filteredRsPast.GroupBy(k => new { k.LandId, k.Description });
                int numOfGroupsPast = groupedRsPast.Count();

                //past - feedback
                var filteredRsPendingFeedbackPast = rs.Where(k => k.CreatedDate >= dateFromPast && k.CreatedDate <= dateToPast && k.FeedbackStatus == FeedbackStatus.Pending).ToList();
                var groupedRsPendingFeedbackPast = filteredRsPendingFeedbackPast.GroupBy(k => new { k.LandId, k.Description });
                int numOfGroupsPendingFeedbackPast = groupedRsPendingFeedbackPast.Count();

                // dto
                numOfDiagnostic = numOfGroups;
                numOfDiagnosticPast = numOfGroupsPast;
                numOfPendingFeedback = numOfGroupsPendingFeedback;
                numOfPendingFeedbackPast = numOfGroupsPendingFeedbackPast;
            }

            DiseaseDiagnosesStatisticDTO dto = new DiseaseDiagnosesStatisticDTO
            {
                numOfDiagnostic = numOfDiagnostic,
                numOfDiagnosticPast = numOfDiagnosticPast,
                numOfPendingFeedback = numOfPendingFeedback,
                numOfPendingFeedbackPast = numOfPendingFeedbackPast
            };

            return _mapper.Map<DiseaseDiagnosesStatisticDTO>(dto);
        }
    }
}
