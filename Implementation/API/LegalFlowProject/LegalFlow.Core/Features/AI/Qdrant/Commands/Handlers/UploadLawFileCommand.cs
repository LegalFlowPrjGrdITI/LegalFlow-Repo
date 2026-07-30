
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileHandler : ResponseHandler,
    IRequestHandler<UploadLawFileCommand, Response<string>>
{
    #region Fields
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IAIManager _aIManager;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IMediator _mediator;

    #endregion

    #region CTORs
    public UploadLawFileHandler(
  IEnumerable<ITextExtractor> extractors,
  LawChunker chunker,
  IAIManager aiManager,
  IStringLocalizer<SharedResources> stringLocalizer,
  IMediator mediator,
  IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _aIManager = aiManager;
        _mediator = mediator;
        _repositoryManager = repositoryManager;
    }
    #endregion

    #region Hadlers
    // Unknown
    public async Task<Response<string>> Handle(UploadLawFileCommand request, CancellationToken ct)
    {
        try
        {
            //await _mediator.Send(
            //     new UploadLawFileToQdrantCommand(
            //         request.FileName, request.PathFile,
            //         request.Extention, request.CollectionName,
            //         request.CategoryId,
            //         request.DocumentId));


            // mark document as completed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Completed,
                    ErrorMessage = null
                })
            );
            return Success<string>(null, null, message: "Success Upoload");
        }
        catch (Exception)
        {

            // mark document as Failed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Failed,
                    ErrorMessage = "برجاء اعداة رفع الملف مرة اخري لمعالجته"
                })
            );
            return BadRequest<string>("Fail Upoload");
        }
    }



    #endregion
}