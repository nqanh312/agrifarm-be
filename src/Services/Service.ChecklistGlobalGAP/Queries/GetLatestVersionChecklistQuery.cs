using Infrastructure.ChecklistGlobalGAP.Context;
using MediatR;
using SharedDomain.Entities.ChecklistGlobalGAP;
using SharedDomain.Repositories.Base;

namespace Service.ChecklistGlobalGAP.Queries
{
    public class GetLatestVersionChecklistQuery : IRequest<Guid>
    {
    }
    public class GetLatestVersionChecklistQueryHandler : IRequestHandler<GetLatestVersionChecklistQuery, Guid>
    {
        private ISQLRepository<ChecklistGlobalGAPContext, ChecklistMaster> _repo;
        public GetLatestVersionChecklistQueryHandler(ISQLRepository<ChecklistGlobalGAPContext, ChecklistMaster> repo)
        {
            _repo = repo;
        }

        public async Task<Guid> Handle(GetLatestVersionChecklistQuery request, CancellationToken cancellationToken)
        {
            var rs = await _repo.GetMany(e => e.IsDeleted == false);
            if (rs != null)
            {
                var id = rs.OrderByDescending(r => r.Version).FirstOrDefault()?.Id;
                return id ?? Guid.Empty;
            }
            return Guid.Empty;
        }
    }
}
