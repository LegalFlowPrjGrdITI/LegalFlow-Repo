using LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Validators
{
    public class AddClaimValidator : AbstractValidator<AddClaimCommand>
    {
        public AddClaimValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Subject).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
