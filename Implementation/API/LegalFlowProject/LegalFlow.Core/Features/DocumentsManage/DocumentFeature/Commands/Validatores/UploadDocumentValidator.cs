using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Validatores;

public sealed class UploadDocumentValidator : AbstractValidator<UploadDocumentCommand>

{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    private static readonly string[] AllowedExtensions =
    [
        ".pdf",".docs",".txt"
    ];

    private static readonly string[] AllowedContentTypes =
    [
        "application/pdf"
    ];

    public UploadDocumentValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .Must(file => file.Length > 0)
            .WithMessage("File is required.");

        RuleFor(x => x.File.Length)
            .LessThanOrEqualTo(MaxFileSize)
            .WithMessage($"Maximum file size is {MaxFileSize / 1024 / 1024} MB.");

        RuleFor(x => x.File.FileName)
            .Must(HaveValidExtension)
            .WithMessage("Only PDF files are allowed.");

        RuleFor(x => x.File.ContentType)
            .Must(HaveValidContentType)
            .WithMessage("Invalid content type.");
    }

    private static bool HaveValidExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName);

        return AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    private static bool HaveValidContentType(string contentType)
    {
        return AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);
    }
}