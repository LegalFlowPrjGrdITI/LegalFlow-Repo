using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Models;
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;
using LegalFlow.Entities.Models;
using Microsoft.AspNetCore.Hosting;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Handlers;


public class LocalFileStorageCommandHandler :
    ResponseHandler,
     IRequestHandler<UploadDocumentCommand, UploadDocumentResponse>

{
    #region Fileds
    private readonly IWebHostEnvironment _environment;
    private readonly IRepositoryManager _repository;
    private readonly IMediator _medaitor;
    //private readonly ICurrentUserService _currentUser;

    #endregion

    #region Constructors
    public LocalFileStorageCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer, IWebHostEnvironment environment, IRepositoryManager repository, IMediator medaitor) : base(stringLocalizer)
    {
        _environment = environment;
        _repository = repository;
        _medaitor = medaitor;
    }

    #endregion


    #region Handle Functions
    public async Task<UploadDocumentResponse> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = request.File.OpenReadStream();

            var storedFile = await _medaitor.Send(new SaveFileCommand(
                stream,
                request.File.FileName,
                request.File.ContentType));

            var document = new Document(
                fileName: storedFile.FileName,
                filePath: storedFile.FilePath,
                contentType: storedFile.ContentType,
                fileSize: storedFile.FileSize,
                uploadedByUserId: Guid.Parse("5f2c0494-3960-45be-b60a-ecb44f44f300"),//_currentUser.UserId,
                caseId: request.CaseId,
                sessionId: request.SessionId,
                consultationId: request.ConsultationId,
                documentCategoryId: request.DocumentCategoryId);

            await _repository.DocumentRepository.AddAsync(document);

            await _repository.DocumentRepository.SaveChangesAsync();

            return new UploadDocumentResponse
            {
                DocumentId = document.Id,
                FileName = document.FileName,
                Status = document.Status
            };
        }
        catch (Exception)
        {

            throw;
        }
    }
    #endregion
}


