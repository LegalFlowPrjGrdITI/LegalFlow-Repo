
using LegalFlow.Core.Features.Admin.Commands.Models;

namespace LegalFlow.Core.Features.Admin.Commands.Validators;

public class ChangeUserStatusValidator : AbstractValidator<ChangeUserStatusCommand>
{
    public ChangeUserStatusValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("معرف المستخدم مطلوب.");

        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("حالة المستخدم غير صالحة.");
    }
}