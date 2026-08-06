using LegalFlow.Core.Features.Courts.Commands.Models;

namespace LegalFlow.Core.Features.Courts.Commands.Validators
{
    public class EditCourtValidator : AbstractValidator<EditCourtCommand>
    {
        public EditCourtValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
            RuleFor(x => x.Name).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
