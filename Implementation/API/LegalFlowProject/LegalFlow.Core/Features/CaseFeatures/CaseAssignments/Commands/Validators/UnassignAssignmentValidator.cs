using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Validators
{
    public class UnassignAssignmentValidator : AbstractValidator<UnassignAssignmentCommand>
    {
        public UnassignAssignmentValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
        }
    }
}
