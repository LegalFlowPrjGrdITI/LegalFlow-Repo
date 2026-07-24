using LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Validators
{
    public class EditCaseValidator : AbstractValidator<EditCaseCommand>
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public EditCaseValidator(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.Required]);

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty])
                .MaximumLength(200);

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty]);
        }
    }
}
