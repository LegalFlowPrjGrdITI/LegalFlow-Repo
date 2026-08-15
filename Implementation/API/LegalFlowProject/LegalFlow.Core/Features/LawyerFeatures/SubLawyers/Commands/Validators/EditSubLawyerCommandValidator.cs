using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Models;

namespace LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Validators;

public class EditSubLawyerCommandValidator : AbstractValidator<EditSubLawyerCommand>
{
    public EditSubLawyerCommandValidator(IStringLocalizer<SharedResources> localizer)
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.Required]);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .MaximumLength(100).WithMessage(localizer[SharedResourcesKeys.MaxLengthis100]);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty])
            .EmailAddress().WithMessage(localizer[SharedResourcesKeys.InvaildCode]);

        RuleFor(x => x.BarNumber)
            .NotEmpty().WithMessage(localizer[SharedResourcesKeys.NotEmpty]);
    }
}
