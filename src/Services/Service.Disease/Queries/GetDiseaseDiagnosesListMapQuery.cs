using AutoMapper; 
using Infrastructure.Disease.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.Disease.DTOs;
using SharedDomain.Entities.Diagnosis;
using SharedDomain.Repositories.Base;

namespace Service.Disease.Queries
{
    public class GetDiseaseDiagnosesListMapQuery : IRequest<List<DiseaseDiagnosesListMapDTO>>
    {
    }

    public class GetDiseaseDiagnosesListMapQueryHandler : IRequestHandler<GetDiseaseDiagnosesListMapQuery, List<DiseaseDiagnosesListMapDTO>>
    {

        private ISQLRepository<DiseaseContext, DiseaseDiagnosis> _repo;
        private readonly IMapper _mapper;

        public GetDiseaseDiagnosesListMapQueryHandler(IMapper mapper, ISQLRepository<DiseaseContext, DiseaseDiagnosis> repo)
        {
            _mapper = mapper;
            _repo = repo;
        }

        public async Task<List<DiseaseDiagnosesListMapDTO>> Handle(GetDiseaseDiagnosesListMapQuery request, CancellationToken cancellationToken)
        {
            // Query data
            var rs = await _repo.GetMany(include: e => e.Include(r => r.PlantDisease!));

            if (rs != null)
            {
                rs = rs.Where(k => k.IsDeleted == false).ToList();
            }

            var groupedRs = rs.GroupBy(k => new { k.PlantDiseaseId, k.LandId });
            var dtoList = new List<DiseaseDiagnosesListMapDTO>();
            foreach (var group in groupedRs)
            {
                var location = ConvertToLocation(group.FirstOrDefault()?.Location);

                var dto = new DiseaseDiagnosesListMapDTO
                {
                    PlantDiseaseId = group.Key.PlantDiseaseId,
                    DiseaseName = group.FirstOrDefault()?.PlantDisease!.DiseaseName,
                    LandId = group.Key.LandId,
                    Location = location
                };

                dtoList.Add(dto);
            }

            return dtoList;
        }

        private Point? ConvertToLocation(string locationString)
        {
            if (string.IsNullOrEmpty(locationString))
                return null;

            var parts = locationString.Split(',');
            if (parts.Length != 2)
                return null;

            var lat = parts[0].Trim();
            var lon = parts[1].Trim();

            return new Point { lat = lat, lon = lon };
        }

    }
}
