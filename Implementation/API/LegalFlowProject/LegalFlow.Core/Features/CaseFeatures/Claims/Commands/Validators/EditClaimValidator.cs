using LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Validators
{
    public class EditClaimValidator : AbstractValidator<EditClaimCommand>
    {
        public EditClaimValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
            RuleFor(x => x.Subject).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
