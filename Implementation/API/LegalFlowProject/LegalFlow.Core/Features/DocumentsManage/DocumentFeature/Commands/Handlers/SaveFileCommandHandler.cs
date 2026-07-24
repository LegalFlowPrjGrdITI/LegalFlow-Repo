using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

public class SaveFileCommandHandler :
    ResponseHandler,
    IRequestHandler<SaveFileCommand, StoredFileResult>

{
    #region Fileds
    private readonly IWebHostEnvironment _environment;

    #endregion

    #region Constructors
    public SaveFileCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer, IWebHostEnvironment environment) : base(stringLocalizer)
    {
        _environment = environment;
    }

    #endregion


    #region Handle Functions
    public async Task<StoredFileResult> Handle(SaveFileCommand request, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(request.originalFileName);

        var storedFileName = $"{Guid.NewGuid()}{extension}";

        var folder = Path.Combine(
            _environment.WebRootPath,
            request.uploadPath,
            DateTime.UtcNow.Year.ToString(),
            DateTime.UtcNow.Month.ToString("00"));

        Directory.CreateDirectory(folder);

        var fullPath = Path.Combine(folder, storedFileName);

        await using var output = new FileStream(fullPath, FileMode.Create);

        await request.stream.CopyToAsync(output, cancellationToken);

        var relativePath = Path.Combine(
            request.uploadPath,
            DateTime.UtcNow.Year.ToString(),
            DateTime.UtcNow.Month.ToString("00"),
            storedFileName)
            .Replace("\\", "/");

        return new StoredFileResult
        {
            FileName = request.originalFileName,
            FilePath = relativePath,
            ContentType = request.contentType,
            Extension = extension,
            FileSize = request.stream.Length
        };
    }


    #endregion
}


