
using LegalFlow.Core.Features.Cases.Commands.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;


namespace LegalFlow.Core.Features.Cases.Commands.Handlers;

public class AssignCourtToCaseHandler : ResponseHandler, IRequestHandler<AssignCourtToCaseCommand, Response<string>>
{
    private readonly IRepositoryManager _repositoryManager;
    private readonly IStringLocalizer<SharedResources> _sharedResources;

    public AssignCourtToCaseHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _sharedResources = stringLocalizer;
        _repositoryManager = repositoryManager;
    }

    public async Task<Response<string>> Handle(AssignCourtToCaseCommand request, CancellationToken cancellationToken)
    {
        var caseEntity = await _repositoryManager.CaseRepository.GetByIdAsync(request.CaseId);
        if (caseEntity == null)
            return NotFound<string>(_sharedResources[SharedResourcesKeys.NotFound]);

        var courtExists = await _repositoryManager.CourtRepository.GetTableNoTracking()
            .AnyAsync(c => c.Id == request.CourtId, cancellationToken);

        if (!courtExists)
            return NotFound<string>(_sharedResources[SharedResourcesKeys.NotFound]);

        caseEntity.CourtId = request.CourtId;
        caseEntity.UpdatedAt = DateTime.UtcNow;

        await _repositoryManager.CaseRepository.UpdateAsync(caseEntity);
        await _repositoryManager.CaseRepository.SaveChangesAsync();

        // Enqueue the indexing job asynchronously after successful database update
        BackgroundJob.Enqueue<IMediator>(m => m.Send(new IndexCaseCommand(caseEntity.Id, caseEntity.CreatedByUserId), CancellationToken.None));

        return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
    }
}