using LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Handlers
{
    public class AddCasePartiesCommandHandler : ResponseHandler,
        IRequestHandler<AddCasePartiesCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public AddCasePartiesCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(AddCasePartiesCommand request, CancellationToken cancellationToken)
        {
            var caseExists = await _repositoryManager.CaseRepository
                .GetTableNoTracking().AnyAsync(c => c.Id == request.CaseId, cancellationToken);
            if (!caseExists) return NotFound<string>();

            var parties = request.Parties.Select(p => new Entities.Models.CaseParty
            {
                CaseId = request.CaseId,
                Name = p.Name.Trim(),
                Role = p.Role.Trim()
            }).ToList();

            await _repositoryManager.CasePartyRepository.AddRangeAsync(parties);
            await _repositoryManager.CasePartyRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }
    }
}