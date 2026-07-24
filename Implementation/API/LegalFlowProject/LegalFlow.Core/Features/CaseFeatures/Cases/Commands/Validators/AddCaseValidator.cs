using LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Validators
{
    public class AddCaseValidator : AbstractValidator<AddCaseCommand>
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public AddCaseValidator(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty])
                .MaximumLength(200);

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty]);

            RuleFor(x => x.StartDate)
                .NotNull().WithMessage(_localizer[SharedResourcesKeys.Required]);
        }
    
}
}
