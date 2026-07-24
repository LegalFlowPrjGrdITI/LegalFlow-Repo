namespace LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;

public sealed record SaveFileCommand(
      Stream stream,
      string originalFileName,
      string contentType,
      string uploadPath)
    : IRequest<StoredFileResult>;


