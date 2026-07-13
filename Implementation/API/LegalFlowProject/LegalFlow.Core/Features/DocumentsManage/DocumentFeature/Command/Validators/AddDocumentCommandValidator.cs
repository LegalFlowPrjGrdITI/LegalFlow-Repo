//using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers.Models;

//public class AddDocumentCommandValidator : AbstractValidator<AddDocumentCommand>
//{
//    private const long MaxFileSize = 5 * 1024 * 1024; //5 MB

//    private readonly string[] AllowedExtensions =
//    {
//        ".pdf",
//        ".doc",
//        ".docx",
//        ".txt"
//    };

//    private readonly string[] AllowedContentTypes =
//    {
//        "application/pdf",
//        "application/msword",
//        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
//        "text/plain"
//    };

//    public AddDocumentCommandValidator(IStringLocalizer<SharedResources> localizer)
//    {
//        RuleFor(x => x.FormFile)
//            .NotNull()
//            .WithMessage(localizer[SharedResourcesKeys.Required])

//            .Must(file => file!.Length > 0)
//            .WithMessage("File cannot be empty.")

//            .Must(file => file!.Length <= MaxFileSize)
//            .WithMessage($"Maximum file size is {MaxFileSize / (1024 * 1024)} MB.")

//            .Must(HaveValidExtension)
//            .WithMessage("Unsupported file extension.")

//            .Must(HaveValidContentType)
//            .WithMessage("Unsupported file type.");

//        RuleFor(x => x)
//            .Must(HaveSingleReference)
//            .WithMessage("Document must belong to exactly one entity.");

//        RuleFor(x => x.CategoryId)
//            .NotEmpty()
//            .WithMessage(localizer[SharedResourcesKeys.Required]);
//    }

//    private bool HaveValidExtension(IFormFile file)
//    {
//        var extension = Path.GetExtension(file.FileName);

//        return AllowedExtensions.Contains(
//            extension,
//            StringComparer.OrdinalIgnoreCase);
//    }

//    private bool HaveValidContentType(IFormFile file)
//    {
//        return AllowedContentTypes.Contains(
//            file.ContentType,
//            StringComparer.OrdinalIgnoreCase);
//    }
//    private bool HaveSingleReference(AddDocumentCommand command)
//    {
//        var count = 0;

//        if (command.CaseId.HasValue)
//            count++;

//        if (command.SessionId.HasValue)
//            count++;

//        if (command.ConsultationId.HasValue)
//            count++;

//        return count == 1;
//    }
//}