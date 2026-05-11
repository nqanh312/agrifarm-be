using AutoMapper;
using Infrastructure.ChecklistGlobalGAP.Context;
using MediatR;
using Service.ChecklistGlobalGAP.DTOs;
using SharedDomain.Defaults;
using SharedDomain.Entities.ChecklistGlobalGAP;
using SharedDomain.Exceptions;
using SharedDomain.Repositories.Base;

namespace Service.ChecklistGlobalGAP.Commnad
{
    public class CreateResponseChecklistGlobalGAPCommand : IRequest<List<ChecklistItemResponseDTO>>
    {
        public ChecklistGlobalGAPCreateResponseRequest? checklistItemResponses { get; set; }
    }
    public class CreateResponseChecklistGlobalGAPCommandHandler : IRequestHandler<CreateResponseChecklistGlobalGAPCommand, List<ChecklistItemResponseDTO>>
    {
        private ISQLRepository<ChecklistGlobalGAPContext, ChecklistItemResponse> _repo;
        private ISQLRepository<ChecklistGlobalGAPContext, ChecklistMapping> _repoMapping;
        private ISQLRepository<ChecklistGlobalGAPContext, ChecklistItem> _repoItem;
        private readonly IUnitOfWork<ChecklistGlobalGAPContext> _context;
        private IMapper _mapper;
        private ILogger<CreateResponseChecklistGlobalGAPCommandHandler> _logger;

        public CreateResponseChecklistGlobalGAPCommandHandler(IUnitOfWork<ChecklistGlobalGAPContext> context, ISQLRepository<ChecklistGlobalGAPContext, ChecklistItemResponse> repo,
            IMapper mapper, ILogger<CreateResponseChecklistGlobalGAPCommandHandler> logger, ISQLRepository<ChecklistGlobalGAPContext, ChecklistMapping> repoMapping, ISQLRepository<ChecklistGlobalGAPContext, ChecklistItem> repoItem)
        {
            _context = context;
            _repo = repo;
            _mapper = mapper;
            _logger = logger;
            _repoMapping = repoMapping;
            _repoItem = repoItem;
        }
        public async Task<List<ChecklistItemResponseDTO>> Handle(CreateResponseChecklistGlobalGAPCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting insert...");
            try
            {
                if (request.checklistItemResponses!.checklistItemResponses!.Count > 0)
                {
                    List<ChecklistItemResponse> listInsert = new List<ChecklistItemResponse>();
                    int countItemResponse = 0;
                    foreach (var item in request.checklistItemResponses!.checklistItemResponses!)
                    {
                        listInsert.Add(new ChecklistItemResponse
                        {
                            ChecklistItemId = item.checklistItemId,
                            ChecklistMappingId = request.checklistItemResponses.checklistMappingId,
                            Level = item.level,
                            Result = item.result,
                            Note = item.note,
                            Attachment = item.attachment
                        });
                        if (item.result != 3 || item.note != null)
                        {
                            countItemResponse++;
                        }
                    }
                    var listItemResponse = await _repo.GetMany(e => e.ChecklistMappingId == request.checklistItemResponses.checklistMappingId);
                    await _repo.RawDeleteBatchAsync(listItemResponse!.ToList());
                    await _repo.AddBatchAsync(listInsert);
                    var rs = _context.SaveChangesAsync(cancellationToken).Result > 0;
                    _logger.LogInformation("End insert...");
                    if (!rs)
                    {
                        return _mapper.Map<List<ChecklistItemResponseDTO>>(null);
                    }
                    var mapping = await _repoMapping.GetOne(r => r.Id == request.checklistItemResponses.checklistMappingId);

                    if (mapping != null)
                    {
                        var countItem = (await _repoItem.GetMany(e => e.ChecklistMasterId == mapping!.ChecklistMasterId && e.IsResponse == true));
                        int count = 0;
                        if (countItem != null)
                        {
                            count = countItem.Count;
                        }
                        mapping.EndDate = null;
                        ChecklistStatus status = ChecklistStatus.Processing;
                        if (count == countItemResponse)
                        {
                            status = ChecklistStatus.Complete;
                            mapping.EndDate = DateTime.Now;
                        }
                        mapping.Status = status;
                        mapping.StartDate = DateTime.Now;
                        await _repoMapping.UpdateAsync(mapping);
                        await _context.SaveChangesAsync();
                    }
                    return _mapper.Map<List<ChecklistItemResponseDTO>>(listInsert);
                } else
                {
                    return _mapper.Map<List<ChecklistItemResponseDTO>>(null);
                }
            } catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                _logger.LogInformation("End insert...");
                throw new NotFoundException("Insert fail!");
            }
        }
    }
}
