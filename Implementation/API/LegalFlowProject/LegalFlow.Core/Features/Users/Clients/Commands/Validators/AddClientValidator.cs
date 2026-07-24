using LegalFlow.Core.Features.Users.Clients.Commands.Models;


namespace LegalFlow.Core.Features.Users.Clients.Commands.Validators
{
    public class AddClientValidator : AbstractValidator<AddClientCommand>
    {
        public AddClientValidator(IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.NationalId).NotEmpty();

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .When(x => x.SendInvite)
                .WithMessage(localizer[SharedResourcesKeys.Required]);
        }
    }
}
