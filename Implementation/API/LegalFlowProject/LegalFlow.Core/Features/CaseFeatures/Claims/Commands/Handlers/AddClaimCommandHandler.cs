using LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models;
using Claim = LegalFlow.Entities.Models.Claim;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Handlers
{
    public class AddClaimCommandHandler : ResponseHandler,
        IRequestHandler<AddClaimCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public AddClaimCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(AddClaimCommand request, CancellationToken cancellationToken)
        {
            var claim = new Claim
            {
                CaseId = request.CaseId,
                Subject = request.Subject.Trim(),
                Facts = request.Facts,
                Requests = request.Requests,
                Amount = request.Amount
            };

            await _repositoryManager.ClaimRepository.AddAsync(claim);
            await _repositoryManager.ClaimRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Added]);
        }
    }
}