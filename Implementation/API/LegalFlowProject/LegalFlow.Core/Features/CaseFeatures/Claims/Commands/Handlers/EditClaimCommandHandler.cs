using LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models;
using Claim = LegalFlow.Entities.Models.Claim;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Handlers
{
    public class EditClaimCommandHandler : ResponseHandler,
        IRequestHandler<EditClaimCommand, Response<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IStringLocalizer<SharedResources> _sharedResources;

        public EditClaimCommandHandler(
            IStringLocalizer<SharedResources> stringLocalizer,
            IRepositoryManager repositoryManager) : base(stringLocalizer)
        {
            _sharedResources = stringLocalizer;
            _repositoryManager = repositoryManager;
        }

        public async Task<Response<string>> Handle(EditClaimCommand request, CancellationToken cancellationToken)
        {
            Console.WriteLine(request);
            var claim = await _repositoryManager.ClaimRepository
                .GetTableAsTracking().Where(c=>c.CaseId==request.Id)
                .FirstOrDefaultAsync( cancellationToken);


            if (claim == null) return NotFound<string>();

            AddClaimCommand command=new AddClaimCommand() { CaseId=request.Id,
                                                           Subject=request.Subject.Trim(),
                                                            Facts=request.Facts,
                                                             Amount=request.Amount,
                                                              Requests=request.Requests};
            //await _mediator.Send(command)

            claim.Subject = request.Subject.Trim();
            claim.Facts = request.Facts;
            claim.Requests = request.Requests;
            claim.Amount = request.Amount;

            await _repositoryManager.ClaimRepository.UpdateAsync(claim);
            await _repositoryManager.ClaimRepository.SaveChangesAsync();

            return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
        }
    }
}
