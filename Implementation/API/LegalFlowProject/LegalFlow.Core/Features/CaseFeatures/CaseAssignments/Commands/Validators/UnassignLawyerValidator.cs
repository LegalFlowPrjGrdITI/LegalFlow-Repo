using FluentValidation;
using LegalFlow.Core.Features.CaseAssignments.Commands.Models;

namespace LegalFlow.Core.Features.CaseAssignments.Commands.Validators;

public class UnassignLawyerValidator : AbstractValidator<UnassignLawyerCommand>
{
    public UnassignLawyerValidator()
    {
        RuleFor(x => x.CaseId).NotEmpty().WithMessage("معرف القضية مطلوب.");
        RuleFor(x => x.LawyerId).NotEmpty().WithMessage("معرف المحامي مطلوب.");
    }
}