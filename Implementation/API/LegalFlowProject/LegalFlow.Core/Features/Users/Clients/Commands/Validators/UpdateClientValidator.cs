using LegalFlow.Core.Features.Users.Clients.Commands.Models;

namespace LegalFlow.Core.Features.Users.Clients.Commands.Validators
{
    public class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
    {
        #region Fields
        private readonly IStringLocalizer<SharedResources> _localizer;
        #endregion

        #region Constructors
        public UpdateClientValidator(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }
        #endregion

        #region Actions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.Name)
                 .NotEmpty().WithMessage(_localizer[SharedResourcesKeys.NotEmpty])
                 .NotNull().WithMessage(_localizer[SharedResourcesKeys.Required]);
        }

        public void ApplyCustomValidationsRules()
        {
            RuleFor(x => x.NationalId)
                .Matches(@"^\d{13,}$")
                .When(x => !string.IsNullOrWhiteSpace(x.NationalId))
                .WithMessage(_localizer[SharedResourcesKeys.NationalIdInvalid]);
        }
        #endregion
    }
}
