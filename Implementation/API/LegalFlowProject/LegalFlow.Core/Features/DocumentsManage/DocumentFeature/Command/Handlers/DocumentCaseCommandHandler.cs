using AutoMapper;
using LegalFlow.Core.Bases;
using LegalFlow.Core.Features.Documents.Commands.Models;
using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Models;
using LegalFlow.Entities.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers;

public class DocumentCaseCommandHandler : ResponseHandler,
    IRequestHandler<AddCaseDocumentCommand, Response<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>>,
    IRequestHandler<EditDocumentCommand, Response<string>>,
    IRequestHandler<DeleteDocumentCommand, Response<string>>
{
    #region Fields
    private readonly IRepositoryManager _repositoryManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;
    #endregion

    #region Constructors
    public DocumentCaseCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IRepositoryManager repositoryManager,
        IHttpContextAccessor httpContextAccessor,
        IMapper mapper,
        IWebHostEnvironment env) : base(stringLocalizer)
    {
        _sharedResources = stringLocalizer;
        _repositoryManager = repositoryManager;
        _httpContextAccessor = httpContextAccessor;
        _mapper = mapper;
        _env = env;
    }
    #endregion

    #region Handle Functions
    // ⬇️ هنا التعديل: تـم تـوحـيـد الـ Return Type بالـ Full Namespace زي الـ Interface اللي فوق بالظبط
    public async Task<Response<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>> Handle(AddCaseDocumentCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserHelper.GetCurrentUserId(_httpContextAccessor);
        if (userId == null) return Unauthorized<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>();

        var document = new Document(
            fileName: request.FileName,
            filePath: request.FilePath,
            contentType: request.FileType,
            fileSize: request.Size,
            uploadedByUserId: userId.Value,
            caseId: request.CaseId,
            documentCategoryId: request.DocumentCategoryId,
            isConfidential: request.IsConfidential
        );

        await _repositoryManager.DocumentRepository.AddAsync(document);
        await _repositoryManager.DocumentRepository.SaveChangesAsync();

        return Created(_mapper.Map<LegalFlow.Core.Features.Documents.Queries.Results.DocumentResponse>(document));
    }

    public async Task<Response<string>> Handle(EditDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = await _repositoryManager.DocumentRepository
            .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (doc == null) return NotFound<string>();

        doc.UpdateDocument(request.DocumentCategoryId, request.IsConfidential);

        await _repositoryManager.DocumentRepository.UpdateAsync(doc);
        await _repositoryManager.DocumentRepository.SaveChangesAsync();

        return Success((string)_sharedResources[SharedResourcesKeys.Updated]);
    }

    public async Task<Response<string>> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = await _repositoryManager.DocumentRepository
            .GetTableAsTracking().FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (doc == null) return NotFound<string>();

        var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", doc.FilePath.TrimStart('/'));
        if (File.Exists(fullPath)) File.Delete(fullPath);

        await _repositoryManager.DocumentRepository.DeleteAsync(doc);
        await _repositoryManager.DocumentRepository.SaveChangesAsync();

        return Success((string)_sharedResources[SharedResourcesKeys.Deleted]);
    }
    #endregion
}