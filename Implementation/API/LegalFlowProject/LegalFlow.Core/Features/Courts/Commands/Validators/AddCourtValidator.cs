

namespace LegalFlow.Core.Features.Courts.Commands.Validators
{
    public class AddCourtValidator : AbstractValidator<AddCourtCommand>
    {
        public AddCourtValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.CaseId).NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);
            RuleFor(x => x.Name).NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
