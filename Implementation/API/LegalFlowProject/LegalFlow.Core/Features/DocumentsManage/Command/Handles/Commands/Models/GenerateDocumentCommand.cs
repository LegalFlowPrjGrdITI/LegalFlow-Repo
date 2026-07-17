using LegalFlow.Entities.Models;

namespace LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Models;

public record GenerateDocumentCommand(
GenerateDocumentRequest GenerateDocumentRequest
) : IRequest<Response<Guid>>;


public record GenerateDocumentRequest(
        string DocumentTitle,
    List<ExportSection> Sections
    );
