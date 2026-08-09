using LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Handlers
{
    public class EditCasePartyCommandHandler : ResponseHandler,
        IRequestHandler<EditCasePartyCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public EditCasePartyCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(EditCasePartyCommand request, CancellationToken cancellationToken)
        {
            var party = await _repositoryManager.CasePartyRepository
                .GetTableAsTracking()
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (party == null) return NotFound<string>();

            party.Name = request.Name.Trim();
            party.Role = request.Role.Trim();

            await _repositoryManager.CasePartyRepository.UpdateAsync(party);
            await _repositoryManager.CasePartyRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}
