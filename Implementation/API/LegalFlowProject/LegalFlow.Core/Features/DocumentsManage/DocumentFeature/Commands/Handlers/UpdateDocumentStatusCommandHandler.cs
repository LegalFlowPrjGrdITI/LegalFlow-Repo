using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Handlers;

public class UpdateDocumentStatusCommandHandler
    : ResponseHandler,
      IRequestHandler<UpdateDocumentStatusCommand, Response<string>>
{
    private readonly IRepositoryManager _repository;

    public UpdateDocumentStatusCommandHandler(
        IRepositoryManager repository,
        IStringLocalizer<SharedResources> localizer) : base(localizer)
    {
        _repository = repository;
    }

    public async Task<Response<string>> Handle(UpdateDocumentStatusCommand request, CancellationToken cancellationToken)
    {
        var document = await _repository.DocumentRepository.GetByIdAsync(request.DocumentId);

        if (document is null)
            return NotFound<string>("Document Not Found");

        switch (request.Status)
        {
            case DocumentStatus.Processing:
                document.MarkProcessing();
                break;

            case DocumentStatus.Completed:
                document.MarkCompleted();
                break;

            case DocumentStatus.Failed:
                document.MarkFailed(request.ErrorMessage ?? "Unknown Error");
                break;

            default:
                return BadRequest<string>("Invalid Document Status");
        }

        //await _repository.DocumentRepository.UpdateAsync(document);
        await _repository.DocumentRepository.SaveChangesAsync();

        return Success("Document status updated successfully.");
    }
}