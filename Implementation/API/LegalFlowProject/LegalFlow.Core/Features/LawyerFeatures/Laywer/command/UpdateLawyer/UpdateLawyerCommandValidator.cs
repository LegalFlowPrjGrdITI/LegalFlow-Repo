using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.LawyerFeatures.Laywer.command.UpdateLawyer
{
    internal class UpdateLawyerCommandValidator : AbstractValidator<UpdateLawyerCommand>
    {
        public UpdateLawyerCommandValidator()
        {
            RuleFor(x => x.Baio)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.image)
               .NotEmpty();

            RuleFor(x => x.Email)
                .EmailAddress();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty();

            RuleFor(x => x.OfficeName)
               .NotEmpty();

            RuleFor(x => x.ExperienceYears)
               .NotEmpty();

            RuleFor(x => x.BarNumber)
               .NotEmpty();

            RuleFor(x => x.OfficeAddress)
               .NotEmpty();

            RuleFor(x => x.Govern)
                .NotEmpty();

            RuleFor(x => x.OfficePhone)
               .NotEmpty();

        }
    }
}
