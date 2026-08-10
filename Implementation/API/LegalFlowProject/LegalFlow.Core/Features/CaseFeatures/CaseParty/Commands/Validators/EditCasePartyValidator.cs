using LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Validators
{
    public class EditCasePartyValidator : AbstractValidator<EditCasePartyCommand>
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public EditCasePartyValidator(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.Required]);

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty])
                .MaximumLength(200);
        }
    }
}
