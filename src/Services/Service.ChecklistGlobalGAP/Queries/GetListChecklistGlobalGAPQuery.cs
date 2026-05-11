using AutoMapper;
using Infrastructure.ChecklistGlobalGAP.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Service.ChecklistGlobalGAP.DTOs;
using SharedDomain.Defaults;
using SharedDomain.Entities.ChecklistGlobalGAP;
using SharedDomain.Repositories.Base;

namespace Service.ChecklistGlobalGAP.Queries
{
    public class GetListChecklistGlobalGAPQuery : IRequest<List<ChecklistMappingDTO>>
    {
        public Guid userId { get; set; }
        public int perPage { get; set; }
        public int pageId { get; set; }
        public string? keyword { get; set; }
        public string[]? searchByDate { get; set; }
        public ChecklistStatus[]? status { get; set; }
        public bool getAllDataFlag { get; set; } = true;
    }

    public class GetListChecklistGlobalGAPQueryHandler : IRequestHandler<GetListChecklistGlobalGAPQuery, List<ChecklistMappingDTO>>
    {
        private ISQLRepository<ChecklistGlobalGAPContext, ChecklistMapping> _repo;
        private readonly IMapper _mapper;
        public GetListChecklistGlobalGAPQueryHandler(IMapper mapper, ISQLRepository<ChecklistGlobalGAPContext, ChecklistMapping> repo)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<List<ChecklistMappingDTO>> Handle(GetListChecklistGlobalGAPQuery request, CancellationToken cancellationToken)
        {
            var rs = await _repo.GetMany(e => e.IsDeleted == false, r => r.Include(x => x.ChecklistMaster!));
            if (rs != null)
            {
               if (request.keyword != null)
                {
                    rs = rs.Where(k => k.ChecklistMaster!.Name!.Contains(request.keyword)).ToList();
                }
                if (request.searchByDate != null)
                {
                    // Search by date
                    DateTime dateFrom;
                    DateTime dateTo;
                    if (DateTime.TryParse(request.searchByDate[0], out dateFrom))
                    {
                        rs = rs.Where(e => e.StartDate >= dateFrom).ToList();
                    }
                    if (DateTime.TryParse(request.searchByDate[1], out dateTo))
                    {
                        rs = rs.Where(e => e.StartDate <= dateTo).ToList();
                    }
                }
                if (request.status != null)
                {
                    rs = rs.Where(e => request.status.Contains(e.Status)).ToList();
                }
                if (request.userId != Guid.Empty)
                {
                    rs = rs.Where(k => k.UserId == request.userId).ToList();
                }
                // Pagination
                if (!request.getAllDataFlag)
                {
                    rs = rs.Skip(request.perPage * (request.pageId - 1)).Take(request.perPage).ToList();
                }
            }
            return _mapper.Map<List<ChecklistMappingDTO>>(rs);
        }

    }

}
