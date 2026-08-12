using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Validators;


public class DocumentAnalysisQueryValidator : AbstractValidator<DocumentAnalysisQuery>
{
    public DocumentAnalysisQueryValidator()
    {
        RuleFor(x => x.FormFile)
            .NotNull()
            .WithMessage("يرجى اختيار مستند للرفع والتحليل.")
            .Must(file => file != null && file.Length > 0)
            .WithMessage("الملف المرفوع فارغ، يرجى اختيار ملف صالح.")
            .Must(file => file == null || file.Length <= 10 * 1024 * 1024)
            .WithMessage("حجم الملف يجب ألا يتجاوز 10 ميجابايت.");

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("يرجى اختيار تصنيف التحليل القانوني (Category).");

        RuleFor(x => x.LawyerPrompt)
            .MaximumLength(2000)
            .WithMessage("تعليمات المحامي يجب ألا تتجاوز 2000 حرف.");
    }
}