using LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Commands.Validators
{
    public class AddSessionValidator : AbstractValidator<AddSessionCommand>
    {
        public AddSessionValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.CaseId).NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
            RuleFor(x => x.Number).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
            RuleFor(x => x.EndAt).GreaterThan(x => x.StartAt).WithMessage("EndAt must be after StartAt");
            RuleFor(x => x.Title).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
