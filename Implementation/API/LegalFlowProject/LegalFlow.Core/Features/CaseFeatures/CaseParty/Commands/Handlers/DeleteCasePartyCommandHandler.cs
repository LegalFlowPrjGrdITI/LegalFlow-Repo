using LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Handlers
{
    public class DeleteCasePartyCommandHandler : ResponseHandler,
        IRequestHandler<DeleteCasePartyCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public DeleteCasePartyCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(DeleteCasePartyCommand request, CancellationToken cancellationToken)
        {
            var party = await _repositoryManager.CasePartyRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (party == null) return NotFound<string>();

            await _repositoryManager.CasePartyRepository.DeleteAsync(party);
            await _repositoryManager.CasePartyRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}
